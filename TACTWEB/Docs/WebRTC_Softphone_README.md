# WebRTC Softphone Integration (Cold Calling)

This document explains the WebRTC softphone module added to the Cold Calling feature, how it is configured, and how developers can maintain or extend it.

## Overview
- SIP over WebSocket client powered by JsSIP.
- Global SIP settings are managed by admin in `Settings/SipSettings.aspx` (stored in `App_Data/sip/global.json`).
- Agent extension is always taken from the logged-in user session (`SessExt`). No user-side setting for extension.
- Softphone popup lives on `ColdCalling/Cold_calling.aspx` and supports dialpad, live timer, and call control.
- After hangup or when closing the popup, the system fetches the latest CDR from the PBX API and auto-fills the Cold Calling form.

## Files
- `ColdCalling/Cold_calling.aspx` – UI edits (Call/Hangup/End & Close buttons, softphone modal, dialpad, display).
- `ColdCalling/Cold_calling.aspx.cs` – server-side glue, `GetLatestCdr` WebMethod, loads SIP config from `App_Data/sip/global.json` and session.
- `Javascript/webrtc-call.js` – JsSIP UA init, call control, dialpad logic, timer, CDR fetch and mapping.
- `Settings/SipSettings.aspx` (+ `.cs`) – admin page to manage global SIP server/WSS/password.
- `ColdCalling/PabxApiHelper.cs` – PABX API helper (login, list CDR).
- `ColdCalling/CdrRecord.cs` – CDR DTO (includes `start_epoch_time`).

## Configuration
1) Admin opens: Settings → SIP Settings
2) Provide:
   - Server (e.g. `sbc.yourdomain.com`) – no protocol
   - WSS URI (any of: `wss://sbc.yourdomain.com:5090`, `sbc.yourdomain.com:5090`, or `["wss://sbc.yourdomain.com:5090"]`)
   - SIP Password (shared or gateway-auth password used by agent extensions)
3) Save. Values are stored in `App_Data/sip/global.json`.

### JsSIP without CDN
- File path used: `plugins/jssip/jssip.min.js`.
- Replace the placeholder file with the official build from `https://github.com/versatica/JsSIP` (dist/jssip.min.js).
- The page `ColdCalling/Cold_calling.aspx` references it via a relative path, no external CDN required.

Notes:
- The UA builds SIP URI as `sip:<SessExt>@<Server>` using the user’s extension from session.
- The WSS value is normalized at runtime (adds `wss://` if missing, accepts simple `host:port` or an array string).

## Usage (Agent)
- In Cold Calling form, click “Call” to open the softphone.
- Use the dialpad or type in the Destination Number field; the display mirrors the number.
- Buttons:
  - Call: start call
  - Hangup: end call
  - End & Close: end call and close popup immediately
  - Process to Cold Calling: fetch latest CDR and fill the form (also done on End/close)
- After the call, Start/End date/time and Duration are auto-mapped; PBX `record_id` is stored in hidden field for saving.

## CDR Mapping Flow
- On hangup/close/process, client calls WebMethod `GetLatestCdr(destination)`.
- Server logs into PABX API and calls `GetCdrList(start, end, session, status, ext)` filtered by logged-in user’s extension.
- The module selects the most recent record matching the destination and returns:
  `start_date, end_date, start_time, end_time, duration_minutes, record_id`.
- Client sets corresponding inputs.

## Developer Notes
- Hidden fields used by JS in `Cold_calling.aspx`:
  - `hdnSipWssUri`, `hdnSipDomain`, `hdnSipUser`, `hdnSipPass`
- JsSIP UA initialization (simplified):
  - WebSocketInterface uses normalized WSS
  - SIP URI: `sip:hdnSipUser@hdnSipDomain`
  - Password: `hdnSipPass`
- UA lifecycle events update status text and toggle Call/Hangup buttons.
- Timer starts on `confirmed` and stops on `ended/failed/hangup`.
- Modal close (X/backdrop) also triggers hangup and CDR fetch.

## Security & Deployment
- `App_Data/sip/global.json` contains sensitive gateway credentials; ensure file access is restricted on server.
- If using self-signed cert on SBC/PBX, browser must trust it for WSS.
- If media path requires STUN/TURN for NAT traversal, configure at SBC level. This module doesn’t store STUN/TURN; add if needed.

## Troubleshooting
- JsSIP “Invalid argument” for WSS:
  - Ensure WSS is a valid URL or `host:port` (normalization will add `wss://`).
- Can’t register/connect:
  - Verify SBC allows WebSocket (WSS) and the certificate is trusted in browser.
- CDR not mapped:
  - Confirm user’s extension in session (`SessExt`) and that PABX API returns the call in the requested time window.

## Extending
- To add call recording URL mapping: enrich `PabxApiHelper` parsing and include field in `GetLatestCdr` return value.
- To restrict who can edit SIP Settings: protect `Settings/SipSettings.aspx` based on `SessGroup` (e.g., only `SUPERADMIN`).
