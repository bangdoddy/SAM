## TACT Phase 2 – System User & Admin Guide

### 1. Overview

This document is a comprehensive guide to the TACT Phase 2 application, covering all main modules, how to navigate the UI, and how background features (like Outlook two‑way sync) work. It also provides a screenshot checklist you can use to assemble a complete product deck for users and stakeholders.

### 2. Key Modules & Menus

- Users and Authentication
  - Login: `Login.aspx`
  - User session, roles, and permissions
- Home & Dashboard
  - Home: `Home.aspx` (KPIs, quick links)
- Leads Management
  - Leads Index: `Leads/Index.aspx`
  - Lead details/history, ownership, filters
- Cold Calling
  - Main: `ColdCalling/Cold_calling.aspx`
  - PABX/WebRTC integration: `ColdCalling/PABX/Cold_calling.aspx`, `Webrtc/`
  - Call history and recordings (if enabled)
- Appointments (Activities)
  - List/Create/Update/Delete: `Appointment/Appointment.aspx`
  - Calendar view: `Appointment/Calendar.aspx`
- Proposal Management
  - `Proposal/Proposal.aspx` (if enabled)
- Groups & Users Admin
  - Groups: `Groups.aspx`
  - Users: `Users.aspx`, `User_profile.aspx`
- Summary & Performance Monitoring
  - Summary pages: `Summary/Index.aspx`, `Summary/Monitoring.aspx`, `Summary/Performance.aspx`
- Outlook Integration (Two‑way)
  - Settings: `OutlookSyncSettings.aspx`
  - Callback: `OutlookSyncCallback.aspx`
  - Processor endpoint: `OutlookSync/OutlookSyncProcessor.aspx`

### 3. Navigation Basics

1) Open the site and login via `Login.aspx`.
2) Use the top navigation/menu to access modules. Recommended order for new users:
   - Home → Leads → Cold Calling → Appointments → Calendar → Summary → Admin (Groups/Users) → Outlook Settings.

### 4. Users & Authentication

- Usernames/passwords stored in the application DB.
- Session configuration (timeout): see `Web.config` → `<sessionState timeout="...">` and Forms auth `<forms timeout="...">`.
- Login performance instrumentation added; slow logins typically caused by DB latency; see ErrorLog XML for `LOGIN_PERF` entries.

### 5. Leads

- Page: `Leads/Index.aspx`
- Capabilities: search, filter, ownership, assignment to call agents or sales, link to related activities (appointments, proposals, attachments).
- Typical flow: Create/Import lead → assign → call via Cold Calling → create appointment → track progress in Summary.

### 6. Cold Calling & Telephony

- Pages: `ColdCalling/Cold_calling.aspx`, `ColdCalling/PABX/Cold_calling.aspx`
- WebRTC/SIP: resources under `Webrtc/` (e.g., `js/phone.js`, `js/jssip.js`).
- Features: dial pad, call logs, device checks, option to record calls (if enabled), integrated with Leads & Appointments.

### 7. Appointments (Activities) & Calendar

- Appointment CRUD: `Appointment/Appointment.aspx`
  - Required fields: Appointment Name, Start/End Date & Time.
  - Optional: Institution, PIC/PIC Number, Product, Remarks.
  - Duration auto‑computed from Start/End.
- Calendar view: `Appointment/Calendar.aspx`
  - Shows application activities and Outlook sync indicators.
  - Color coding for sync status (synced/unsynced) when available.

### 8. Proposals (If enabled)

- Page: `Proposal/Proposal.aspx`
- Attachments stored via shared `Attachments` table and SPs.

### 9. Groups, Users & Profiles (Admin)

- Groups: set role/permissions by group; `Groups.aspx`.
- Users: manage accounts, update profiles; `Users.aspx`, `User_profile.aspx`.

### 10. Summary & Performance

- Pages: `Summary/Index.aspx`, `Summary/Monitoring.aspx`, `Summary/Performance.aspx`.
- KPIs: calls made, appointments created/closed, success ratios, team/agent breakdowns.

### 11. Outlook Two‑Way Sync (High‑level)

- Settings & Consent
  - Configure AAD app in `OutlookSyncSettings.aspx`.
  - Grant delegated consent via `GetAuthorizationUrl` → `OutlookSyncCallback.aspx` → tokens saved via `sp_OutlookUserTokens`.
- Push (App → Outlook)
  - On save/update, a queue job is inserted; processor pushes to Graph.
  - If linked, PATCH existing event; else POST new event.
- Pull (Outlook → App)
  - Processor enqueues pulls for consenting users; uses Graph delta.
  - Missing fields (subject/body/location) are fetched via `/me/events/{id}`.
  - Linking:
    - If status row exists with `AppointmentId>0` → update appointment.
    - If not linked or `AppointmentId=0` → create new appointment and link with `OutlookEventId`.
- Processor URL for scheduler: `OutlookSync/OutlookSyncProcessor.aspx?max=10`.

For deeper technical details (functions, tables, SPs), see `OutlookSync/OutlookSync_README.md`.

### 12. Configuration & Deployment

- Web.config
  - Connection strings: `constrmf`, `conaskes`.
  - Auth: Forms auth and Session timeout.
  - Azure AD config for Outlook sync.
- Database
  - Appointment product optional: `Appointments.product_id` nullable; SPs use LEFT JOIN.
  - Queues/logs for sync as described in Outlook README.
- Build/Run
  - Restore NuGet packages, build via MSBuild.
  - Run with IIS Express or deploy to IIS.
- Scheduler
  - Windows Task Scheduler hits the processor URL at intervals.

### 13. Troubleshooting

- Slow Login: check DB and `LOGIN_PERF` metrics in ErrorLog.
- Outlook consent: re‑run consent if tokens expired or consent_required.
- Outlook pull returns no changes: clear delta token for the user and run again.
- Processor timeouts: reduce `max`, increase AsyncTimeout on `OutlookSyncProcessor.aspx` (integer seconds), or schedule more frequent runs with smaller batches.
- Missing Product: Product field is optional by design; DB and UI allow NULL.

### 14. Screenshot Checklist (for documentation package)

- Authentication
  - Login page
  - Main dashboard/menu
- Leads
  - Leads list
  - Lead details/history
- Cold Calling
  - Call UI (dial pad), device permission prompts
  - Call logs
- Appointments
  - Add/Edit form (highlight subject/time/duration mapping)
  - Appointment grid after save
- Calendar
  - Calendar with events, sync indicators
- Outlook Settings
  - Settings page (mask secrets)
  - Microsoft consent popup
  - Callback success
- Summary/Monitoring/Performance
  - KPIs and charts
- Admin
  - Users page, Groups page
- DB (mask sensitive data)
  - OutlookSyncQueue rows
  - OutlookSyncStatus with `AppointmentId` and `OutlookEventId`
  - OutlookDeltaTokens

### 15. Contact & Change Log

- Keep a change log section here as you iterate (features added, SP alterations, UI tweaks).



