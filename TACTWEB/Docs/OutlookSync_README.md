# Outlook Calendar Sync Integration

This document provides setup instructions for integrating Outlook Calendar synchronization with your ASP.NET application.

## Overview

The Outlook Sync feature allows you to:
- Sync appointment data from your application to Outlook Calendar
- Track sync status for each appointment (synced/unsynced)
- Configure real-time sync or manual sync
- Monitor sync activities and errors
- Manage API credentials through a settings page
- Queue and process two-way sync in the background to avoid blocking the main app

## Prerequisites

1. **Azure AD Application Registration**
2. **Microsoft Graph API Permissions**
3. **Database Setup**
4. **NuGet Package Installation**

## Setup Instructions

### 1. Azure AD Application Registration

1. Go to [Azure Portal](https://portal.azure.com)
2. Navigate to **Azure Active Directory** > **App registrations**
3. Click **New registration**
4. Fill in the application details:
   - **Name**: Your Application Name (e.g., "TACT Outlook Sync")
   - **Supported account types**: Accounts in this organizational directory only
   - **Redirect URI**: Leave blank for now
5. Click **Register**

APP CLIENT ID : 19a0c628-89d0-4efc-8030-a9b96c68b1f8
CLIENT SECRET : y6j8Q~d1b9xlMwfmr5uOmlYsWDGgOLhj77P.7cQm
DIRECTORY (TENANT ID) : 32105db1-8a90-4d28-b30a-ff67a0648acb

### 2. Configure API Permissions

1. In your registered app, go to **API permissions**
2. Click **Add a permission**
3. Select **Microsoft Graph**
4. Choose **Application permissions**
5. Add the following permissions:
   - `Calendars.ReadWrite`
   - `User.Read.All`
6. Click **Grant admin consent** for your organization

### 3. Create Client Secret

1. Go to **Certificates & secrets**
2. Click **New client secret**
3. Add a description and set expiration
4. Click **Add**
5. **Important**: Copy the secret value immediately (you won't be able to see it again)

### 4. Get Application Information

Collect the following information from your Azure AD app:
- **Application (client) ID**
- **Directory (tenant) ID**
- **Client secret** (from step 3)

### 5. Database Setup
### 6. Background Queue Processing (Recommended)

To ensure smooth two-way sync without blocking user requests, sync jobs are enqueued and processed out-of-band.

- Queue storage: table `dbo.OutlookSyncQueue`
- Controller SP: `dbo.sp_OutlookSync_Queue`
- Processor endpoint: `OutlookSync/OutlookSyncProcessor.aspx`

How it works:
- When an appointment is created/updated, we enqueue a job instead of calling Microsoft Graph inline.
- A scheduler (Windows Task Scheduler, Azure WebJob, or any uptime pinger) calls:
  `https://<your-host>/OutlookSync/OutlookSyncProcessor.aspx?max=10`
  This processes up to `max` queued jobs per invocation.

Security:
- Protect the processor endpoint with IP restrictions and/or an auth layer.

Notes:
- The processor currently supports the "to_outlook" direction (app -> Outlook) for upsert.
- Extend `ProcessSyncQueue` for "from_outlook" to pull changes via Microsoft Graph delta queries if needed.

### 7. Two-way Sync Flow

- **App → Outlook**: on save, a job is enqueued. The processor picks it up and syncs using delegated permissions (per-user tokens). If user consent is missing/expired, the job fails and is recorded for review.
- **Outlook → App**: the processor uses Microsoft Graph delta queries to pull changed events and upsert local appointments, storing the `@odata.deltaLink` per user in `OutlookDeltaTokens` for efficient subsequent pulls.

Conflict policy (simple, can be adjusted):
- If a local appointment is linked (via `OutlookEventId`), Outlook becomes source of truth for subject/time/body fields when a newer `lastModifiedDateTime` is detected from Outlook.
- If no link exists, new Outlook events become new local appointments and are linked by setting `OutlookEventId`.
- For custom fields (e.g., `Institution`, `ProductId`), current implementation preserves existing local values unless explicitly set. Extend mapping rules as needed.

### 8. Troubleshooting

- If you see errors like transactions not complete or request timeouts, ensure you are not running sync inline in the web request. Use the queue.
- Check `sp_OutlookSync_Log` and `dbo.OutlookSyncQueue.ErrorMessage` for details.
- Verify AAD credentials in `Web.config` and token validity in `sp_OutlookUserTokens`.

## Testing Guide

### Prerequisites (once)
- **App settings**: Verify `AzureAD:ClientId`, `AzureAD:ClientSecret`, `AzureAD:TenantId` in `Web.config`.
- **DB objects**: Run `OutlookSync/OutlookSyncStoredProcedures.sql` so these exist:
  - `sp_OutlookSync_Settings`, `sp_OutlookSync_Status`, `sp_OutlookSync_Log`, `sp_OutlookUserTokens`
  - `OutlookSyncQueue`, `sp_OutlookSync_Queue`
  - `OutlookDeltaTokens`, `sp_OutlookDeltaTokens`
- **Protect processor URL**: Restrict `OutlookSync/OutlookSyncProcessor.aspx` by IP/auth in IIS.
- **make sure OutlookUserTokens is clear after deploy.

### 1) Get user consent (delegated permissions)
- Open a consent URL generated from `GetAuthorizationUrl(settings, redirectUri, userEmail)` and sign in.
- Ensure the redirect goes to `OutlookSyncCallback.aspx` and stores tokens.
- Verify a row in tokens via `sp_OutlookUserTokens` for the user: AccessToken, RefreshToken, ExpiryDate present.

### 2) Enable real-time sync flag
- Set `IsRealtimeSync = 1` in settings UI or via `sp_OutlookSync_Settings`.
- Note: The app enqueues work; Graph API calls occur via the background processor.

### 3) Test App → Outlook (create/update)
- Create or update an appointment in `Appointment/Appointment.aspx`.
- Confirm a row in `OutlookSyncQueue` with `Status='queued'`.
- Process jobs by calling `https://<your-host>/OutlookSync/OutlookSyncProcessor.aspx?max=10`.
- Verify:
  - New/updated event appears in Outlook calendar for the user.
  - `OutlookSyncQueue.Status` becomes `done`.
  - `sp_OutlookSync_Status` contains `OutlookEventId` linked to the appointment and `IsSynced=1`.

### 4) Test Outlook → App (create)
- Create an event in Outlook for the same user account.
- Call the processor URL again: `https://<your-host>/OutlookSync/OutlookSyncProcessor.aspx?max=10`.
- Verify:
  - A new appointment exists in the app (check `Appointment/Calendar.aspx`).
  - `sp_OutlookSync_Status` shows the new `OutlookEventId` and created `AppointmentId`.
  - `OutlookDeltaTokens` contains a `DeltaLink` for the user.

### 5) Test Outlook → App (update)
- Modify the Outlook event (subject/time/body).
- Run the processor again.
- Verify the local appointment updates (linked items prefer Outlook for subject/time/body).

### 6) Conflict policy check
- Change the same linked appointment in the app and in Outlook.
- Run the processor.
- Verify local subject/time/body reflect Outlook values; custom fields (e.g., `Institution`, `ProductId`) remain unchanged unless mapped.

### 7) Scheduling and performance
- Start with `?max=10` per run to avoid load; adjust as needed.
- Schedule a periodic call (e.g., every minute) via Windows Task Scheduler:
  - PowerShell: `Invoke-WebRequest -Uri "https://<your-host>/OutlookSync/OutlookSyncProcessor.aspx?max=10" -UseBasicParsing | Out-Null`
- If throttled by Graph, reduce `max` or add backoff logic.

### Scheduler-friendly endpoint

- You can call the processor with no parameters and it will:
  - Enqueue Outlook → App pulls for all consenting users (tokens exist), then
  - Process up to `max` jobs.
- Example (no params):
  - `https://<your-host>/OutlookSync/OutlookSyncProcessor.aspx?max=10`
- To target a single user instead (optional):
  - `https://<your-host>/OutlookSync/OutlookSyncProcessor.aspx?user=user@domain.com&direction=from_outlook&max=10`

## End-to-end flow (consent → two-way sync)

This section describes the complete mechanism from user consent to two-way synchronization, including core functions and database objects used by the system.

### 1) Delegated consent (per user)

- Function: `OutlookSyncLibrary.GetAuthorizationUrl(settings, redirectUri, userEmail)`
  - Builds the Microsoft identity authorization URL with scopes: `Calendars.ReadWrite User.Read offline_access`, includes `prompt=consent`.
  - You must register the exact `redirectUri` in Azure AD App Registration.

- Page: `OutlookSyncCallback.aspx`
  - Obtains `code` and `state` from query.
  - Validates `state` via `ValidateAuthState`.
  - Exchanges `code` → tokens using `OutlookSyncLibrary.GetUserAccessToken(settings, authorizationCode, redirectUri, userEmail)`.
    - Tokens saved via `sp_OutlookUserTokens` (AccessToken, RefreshToken, ExpiresAt).
  - Refresh logic (when expired) uses delegated scopes at `https://login.microsoftonline.com/common/oauth2/v2.0/token`.

- Token storage
  - Procedure: `sp_OutlookUserTokens` (actions: GET_USER_TOKEN, INSERT_TOKEN, UPDATE_TOKEN)
  - Table columns (typical): `UserEmail, AccessToken, RefreshToken, ExpiryDate`.

### 2) App → Outlook (push)

- Trigger (example): `Appointment/Appointment.aspx.cs`
  - After insert/update, instead of calling Graph inline, it enqueues a job: `outlookSync.EnqueueAppointmentSync(appointmentId, Sessemail, "to_outlook", "upsert");`
  - This keeps the main request fast and avoids transaction timing issues.

- Queue object
  - Table: `OutlookSyncQueue`
    - Columns: `Id, AppointmentId, UserEmail, Direction, JobAction, OutlookEventId, Status, ErrorMessage, CreatedAt, UpdatedAt`
  - Procedure: `sp_OutlookSync_Queue`
    - Actions: `INSERT, FETCH_NEXT, MARK_PROCESSING, MARK_DONE, MARK_FAILED`
  - Enqueue pre-fills `OutlookEventId` for updates (PATCH) when a link exists; otherwise NULL (POST create).

- Processor endpoint: `OutlookSync/OutlookSyncProcessor.aspx`
  - Async WebForms pattern (RegisterAsyncTask) calling `OutlookSyncLibrary.ProcessSyncQueue(max)`.
  - With no parameters it auto-enqueues `from_outlook` jobs for all consenting users, then processes up to `max` jobs.

- Processing (to_outlook)
  - Function: `SyncAppointmentToOutlookWithDelegatedPermissions(appointmentId, userEmail)`
  - When linked (has OutlookEventId) → PATCH `/me/events/{id}`; else → POST `/me/events`.
  - On success, updates link via `UpdateAppointmentSyncStatus(appointmentId, outlookEventId, true)`.
  - Status/log stored with `sp_OutlookSync_Status` and `sp_OutlookSync_Log`.

### 3) Outlook → App (pull)

- Processor auto-enqueues `from_outlook` jobs for all users with tokens (or target a single user via `?user=...&direction=from_outlook`).
  - Function: `GetConsentingUserEmails()` reads user list from token table.

- Delta mechanism
  - Functions: `GetDeltaLink`, `SaveDeltaLink`, `ClearDeltaLink` (table: `OutlookDeltaTokens(UserEmail, DeltaLink, UpdatedAt)`; proc: `sp_OutlookDeltaTokens` GET/UPSERT). 
  - Initial run uses `GET https://graph.microsoft.com/v1.0/me/events/delta` without parameters.
  - Subsequent runs use the last `@odata.deltaLink`.
  - If this is the first sync for the user (`OutlookSyncStatus` empty) but a `DeltaLink` exists, the code automatically clears the token to force a full snapshot.

- Mapping workflow per event
  - Delta page can omit fields; if critical fields (subject/body/location) are missing, the code calls `GET /me/events/{id}` (id URL-encoded) to fetch full details.
  - Link resolution:
    - Proc: `sp_OutlookSync_Status` action `SELECT_BY_EVENT_ID` returns a row if already linked.
    - If it returns a valid `AppointmentId` → `UpsertAppointmentFromOutlook(appointmentId, subject, start, end, body, location)` updates the record.
    - If not linked or `AppointmentId`=0 → `CreateAppointmentFromOutlook(subject, start, end, body, location, userEmail)` inserts a row via `sp_Appointment` (returns `LastID` or falls back by matching), then `UpdateAppointmentSyncStatus(newId, eventId, true)` creates the link.

- Stored procedures and tables involved
  - `sp_OutlookSync_Status` (actions: `SELECT, UPDATE, GET_EVENT_ID, SELECT_BY_EVENT_ID, STATS`)
  - `OutlookSyncStatus` (columns typical): `AppointmentId, UserEmail, IsSynced, OutlookEventId, SyncDate, ErrorMessage`
  - `sp_Appointment` (actions: `INSERT, UPDATE, DELETE`)
  - `OutlookDeltaTokens` (as above)
  - `OutlookSync_Log` for auditing

### 4) Scheduling

- Preferred single URL for Task Scheduler/cron:
  - `https://<your-host>/OutlookSync/OutlookSyncProcessor.aspx?max=10`
  - Behavior: enqueues from_outlook for all consenting users and processes up to `max` jobs.
  - Optional targeted run: `?user=user@domain.com&direction=from_outlook&max=10`

### 5) Reset / full re-sync

- Per user:
  - `DELETE FROM OutlookDeltaTokens WHERE UserEmail = 'user@domain.com';`
  - (Opsional) `UPDATE OutlookSyncStatus SET IsSynced = 0, OutlookEventId = NULL WHERE UserEmail = 'user@domain.com';`
  - Then call processor.

- All users (snapshot ulang):
  - `DELETE FROM OutlookDeltaTokens;`
  - (Opsional) `UPDATE OutlookSyncStatus SET IsSynced = 0, OutlookEventId = NULL;`
  - Then call processor.

### 6) Error handling / diagnostics

- Failures from Graph are logged via `LogError(method, message)` into `sp_OutlookSync_Log`.
- Queue entries marked `failed` store the `ErrorMessage` in `OutlookSyncQueue`.
- `RefreshUserAccessToken` logs `consent_required` errors; users must re-consent via the authorization flow.

### 7) Notes

- Delta endpoint does not support `$select/$filter/$orderby`.
- Some records may be `seriesMaster`; if you need instances, call `/me/events/{id}/instances`.
- We use delegated tokens at the `common` endpoint to support both AAD and personal Microsoft accounts.

### Key functions (reference)

- Consent / tokens: `GetAuthorizationUrl`, `GetUserAccessToken`, `HasUserConsent`, `RefreshUserAccessToken`, `ValidateAuthState`, `StoreAuthState`, `StoreUserTokens`, `UpdateUserToken`.
- Queue: `EnqueueAppointmentSync`, `ProcessSyncQueue`, `GetConsentingUserEmails`.
- Push: `SyncAppointmentToOutlookWithDelegatedPermissions`.
- Pull: `PullChangesFromOutlook`, `GetDeltaLink`, `SaveDeltaLink`, `ClearDeltaLink`, `FetchEventDetails`.
- Mapping: `GetExistingOutlookEventId`, `UpdateAppointmentSyncStatus`, `CreateAppointmentFromOutlook`, `UpsertAppointmentFromOutlook`, `FindAppointmentIdByFields`.


1. Execute the SQL script `OutlookSyncStoredProcedures.sql` in your database
2. This will create:
   - `OutlookSyncSettings` table
   - `OutlookSyncStatus` table
   - `OutlookSyncLog` table
   - Required stored procedures

### 6. NuGet Package Installation

The following packages have been added to `packages.config`:
- Microsoft.Graph (v5.36.0)
- Microsoft.Graph.Auth (v1.0.0-preview.7)
- Microsoft.Graph.Core (v3.0.13)

To install these packages:
1. Open the solution in Visual Studio
2. Right-click on the solution and select "Restore NuGet Packages"
3. Or use Package Manager Console: `Update-Package -reinstall`

### 7. Application Configuration

1. Access the Outlook Sync Settings page: `/OutlookSyncSettings.aspx`
2. Enter your Azure AD application credentials:
   - Client ID
   - Client Secret
   - Tenant ID
3. Configure sync settings:
   - Enable/disable real-time sync
   - Test the connection
4. Save the settings

## Features

### 1. Outlook Sync Library (`OutlookSyncLibrary.cs`)

Located in: `TACT/OutlookSync/OutlookSyncLibrary.cs`

**Key Methods:**
- `GetAccessToken()`: Authenticates with Microsoft Graph API
- `SyncAppointmentToOutlook()`: Syncs individual appointments
- `GetSyncSettings()`: Retrieves sync configuration
- `GetAppointmentsSyncStatus()`: Gets sync status for appointments
- `LogSyncActivity()`: Logs sync activities

### 2. Settings Page (`OutlookSyncSettings.aspx`)

Located in: `/OutlookSyncSettings.aspx`

**Features:**
- API credential management
- Real-time sync configuration
- Connection testing
- Manual sync trigger
- Sync status dashboard
- Activity log viewer

### 3. Calendar Integration

**Modified Files:**
- `Calendar.aspx.cs`: Shows sync status with color coding
  - Green: Synced appointments
  - Yellow: Unsynced appointments
- `Appointment.aspx.cs`: Auto-sync on save (if real-time sync enabled)

### 4. Visual Indicators

- **Calendar View**: Appointments show sync status with colors and icons
  - ✓ Green: Successfully synced
  - ⚠ Yellow: Pending sync

## Usage

### Manual Sync
1. Go to Outlook Sync Settings page
2. Click "Sync All Appointments Now"
3. Monitor the sync log for results

### Real-time Sync
1. Enable "Real-time Sync" in settings
2. New/updated appointments will automatically sync to Outlook
3. Check the calendar view for sync status

### Monitoring
1. View sync statistics on the settings page
2. Check the activity log for detailed sync history
3. Monitor error messages for troubleshooting

## Troubleshooting

### Common Issues

1. **Authentication Errors**
   - Verify Client ID, Client Secret, and Tenant ID
   - Check Azure AD app permissions
   - Ensure admin consent is granted

2. **Sync Failures**
   - Check internet connectivity
   - Verify appointment data completeness
   - Review error logs in the activity log

3. **Permission Issues**
   - Only ADMIN and SUPERADMIN users can access settings
   - Verify user roles in the application

### Error Logs

Check the following for error information:
- Application error logs
- Outlook Sync activity log (in settings page)
- Database `OutlookSyncLog` table

## Security Considerations

1. **Client Secret**: Store securely, never expose in client-side code
2. **Database**: Encrypt sensitive configuration data
3. **Access Control**: Restrict settings page to authorized users only
4. **Audit Trail**: All sync activities are logged for monitoring

## Support

For technical support:
1. Check the activity log for error details
2. Verify Azure AD configuration
3. Test API connectivity using the "Test Connection" feature
4. Review database logs for detailed error information

---

**Note**: This integration requires appropriate Microsoft 365 licenses and permissions for the users whose calendars will be accessed.