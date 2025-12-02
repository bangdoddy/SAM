'use strict';

/*
 * Dinstar WebRTC API v1.18.0
 * © 2023 Dinstar Ltd. All rights reserved.
 *
 */

class DinstarUA {
    constructor() {
        this.browser = '';       // chrome, firefox, edge, other
        this.browserVersion = 0; // version major number.
        this.browserName = '';   // name with version
        this._detectBrowser();
        this._isInitialized = false;
        this.AUDIO = Symbol('audio');
        this.VIDEO = Symbol('video');
        this.RECVONLY_VIDEO = Symbol('recvonly_video');
        this.account = {
            user: null,
            userAuth: null,
            displayName: null,
            password: null,
            registerExpires: 600,
            useSessionTimer: false
        };
        this.activeCalls = 0;
        this.constraints = {
            chrome: { audio: true, video: true },
            firefox: { audio: true, video: true },
            safari: { audio: true, video: true },
            ios_safari: { audio: true, video: true },
            other: { audio: true, video: true }
        };
        this.credentials = [];
        this.dtmfUseWebRTC = true;
        this.dtmfDuration = 250;
        this.dtmfInterToneGap = 250;
        this.enableAddVideo = false;
        this.jssipUA = null;
        this.listeners = {};
        this.modes = { // default values for modes and fixes.
            video_call_audio_answer_firefox_fix: true, // use fix
            video_call_audio_answer_safari_fix: true, // true: for Safari versions < 14. ('force' for all versions)
            ice_timeout_fix: 2000,             // ICE gathering timeout (ms)
            chrome_rtp_timeout_fix: 13,        // Currently Chrome don't set 'failed' status to icestate
            sbc_ha_pairs_mode: undefined,      // Set e.g. 15 (seconds) when used multiple URL of HA SBC pairs
            ringing_header_mode: undefined,    // Add extra header(s) to response 180 ringing
            sbc_switch_register5xx_mode: true, // Switch SBC if received REGISTER 5xx.
            cache_register_auth_mode: true,    // Next REGISTER includes authorization header from previous one.
            check_remote_sdp_mode: true        // Check remote SDP at every re-negotiation, and if need print 'DS:SDP' warning
        };
        this.networkPriority = undefined;
        this.oauthToken = null;
        this.oauthTokenUseInInvite = true;
        this.replacedCall = null;
        this.registerExtraHeaders = null;
        this.reconnectMin = 2;
        this.reconnectMax = 30;
        this.serverConfig = {};
        this.userAgent = undefined;
        this.wsSocket = null;
        this.wsOnMessage = null;
        this.wsPingMs = 0;
        this.wsOrigPingMs = 0;
        this.wsThrottlingPingMs = 0;
        this.wsVisibility = false;
        this.wsCall = false;
        this.wsLog = 0;
        this.wsPongTimeout = true;
        this.wsIsThrottling = false;
        this.wsPingJob = null;
        this.wsPingTime = null;
        this.wsNextPingTime = null;
        this.wsPongReceived = false;
        this.wsPongSupported = null;
        this.wsPongTimeoutTime = null;
        this.wsPongDelays = null;
        this.wsPongDelaysIx = 0;
        this.wsPongReport = 0;
        this.wsPongReportCounter = 0;
        this.wsPongDist = false;
        this.webrtcapi = DinstarWebRTCApi;
        DinstarUA.dsLog = console.log;
        this.audioCtx = {
            audioContext: new (window.AudioContext || window.webkitAudioContext)(),
            gainNode: null,
            audioSource: null,
            audioSourceStream: null,
            audioDestination: null,
            gainValue: 2,
            gainTime: 13
        }
        this.record = {
            isRecordAudio: false,
            localRecorder: new MRecorder(),
            remoteRecorder: new MRecorder(),
            fileSystemDirectoryHandle: null,
            isRecordSpecifiedDuration: false,
            recordSpecifiedDuration: 10,
            limitMaxNum: 10,
            currentFileNames: [],
        }

        DinstarUA.jssipLog = null;
        if (DinstarUA.ua === undefined)
            DinstarUA.ua = this;
        return DinstarUA.ua;
    }

    setDirectoryPicker() {
        if (window.showDirectoryPicker) {
            window.showDirectoryPicker({ mode: "readwrite" }).then((fileSystemDirectoryHandle) => {
                this.record.fileSystemDirectoryHandle = fileSystemDirectoryHandle
                this.record.currentFileNames = []
            })
        } else {
            return Promise.reject('showDirectoryPicker not supported');
        }
    }

    getGainValue() {
        return this.audioCtx.gainValue
    }

    setGainValue(value) {
        this.audioCtx.gainValue = value
    }

    getGainTime() {
        return this.audioCtx.gainTime
    }

    setGainTime(seconds) {
        this.audioCtx.gainTime = seconds
    }

    getRecordLimitNum() {
        return this.record.limitMaxNum
    }

    setRecordLimitNum(num) {
        this.record.limitMaxNum = num
    }

    isRecordAudio() {
        return this.record.isRecordAudio
    }

    enableRecordAudio(enable) {
        this.record.isRecordAudio = enable
    }

    isRecordSpecifiedDurationAudio() {
        return this.record.isRecordSpecifiedDuration
    }

    enableRecordSpecifiedDurationAudio(enable) {
        this.record.isRecordSpecifiedDuration = enable
    }

    setRecordSpecifiedDuration(seconds) {
        this.record.recordSpecifiedDuration = seconds
    }

    getRecordSpecifiedDuration() {
        return this.record.recordSpecifiedDuration
    }

    dsCheckAvailableDevices() {
        return this.webrtcapi.dsCheckAvailableDevices();
    }

    isDsInitialized() {
        return this._isInitialized;
    }

    initDsUA(autoLogin = true, autoJsSIPLog = true) {
        DinstarUA.dsLog(`DS: initDsUA() autoLogin=${autoLogin} autoJsSIPLog=${autoJsSIPLog}`);
        if (this._isInitialized)
            return;
        this._isInitialized = true;
        if (autoJsSIPLog) {
            JsSIP.debug.enable('JsSIP:*');
            JsSIP.debug.formatArgs = function () {
                if (DinstarUA.jssipLog)
                    this.log = DinstarUA.jssipLog;
            };
        } else {
            JsSIP.debug.disable('JsSIP:*');
        }

        let sockets = [];
        for (let address of this.serverConfig.addresses) {
            if (address instanceof Array) {
                // 'address' or ['address', weight]
                let socket = new JsSIP.WebSocketInterface(address[0]);
                sockets.push({ socket: socket, weight: address[1] });
            } else {
                sockets.push(new JsSIP.WebSocketInterface(address));
            }
        }

        let config = {
            uri: 'sip:' + this.account.user + '@' + this.serverConfig.domain,
            contact_uri: 'sip:' + this.account.user + '@' + this._randomToken(12) + '.invalid;transport=ws',
            authorization_user: this.account.authUser,
            password: this.account.password,
            display_name: this.account.displayName,
            sockets: sockets,
            connection_recovery_min_interval: this.reconnectMin,
            connection_recovery_max_interval: this.reconnectMax,
            user_agent: this.userAgent,
            register: autoLogin,
            register_expires: this.account.registerExpires,
            session_timers: this.account.useSessionTimer
        };

        this.jssipUA = new JsSIP.UA(config);
        this.jssipUA.modes = this.modes;
        for (let credential of this.credentials) {
            this.jssipUA.addDsCredential(credential);
            this.credentials = [];
        }
        this._setDsUACallbacks();
        this.setDsRegisterExtraHeaders(this.registerExtraHeaders);
        this.jssipUA.start();
    }

    deinitDsUA() {
        this._isInitialized = false;
        this.jssipUA && this.jssipUA.stop();
    }

    setDsListeners(listeners) {
        DinstarUA.dsLog('DS: setDsListeners()');
        for (let listenerMethod of ['loginStateChanged', 'incomingCall', 'outgoingCallProgress', 'callConfirmed',
            'callShowStreams', 'callHoldStateChanged', 'callTerminated']) {
            if (listenerMethod in listeners)
                continue;
            throw 'listener missed : ' + listenerMethod;
        }
        this.listeners = listeners;
    }

    /**
     * Send REGISTER (and periodically resend) to SBC server
     */
    dsRegister() {
        DinstarUA.dsLog('DS: dsRegister()');
        this.jssipUA.register();
    }

    dsUnregister() {
        DinstarUA.dsLog('DS: dsUnregister()');
        if (this.jssipUA.isRegistered()) {
            this.jssipUA.unregister();
        }
    }

    switchDsSBC(unregister = true) {
        DinstarUA.dsLog('DS: switchDsSBC()');
        return this.jssipUA.switchSBC(unregister);
    }


    /**
     * videoOption = phone.AUDIO, phone.VIDEO or false(=phone.AUDIO) true(=phone.VIDEO)
     */
    dsCall(videoOption, callTo, extraHeaders = null, extraOptions = null) {
        DinstarUA.dsLog(`DS: dsCall ${videoOption.description} to ${callTo}`);
        if (typeof videoOption !== 'symbol' || ![DinstarUA.ua.AUDIO, DinstarUA.ua.VIDEO].includes(videoOption))
            throw 'Illegal videoOption=' + videoOption.toString();

        videoOption = videoOption === DinstarUA.ua.VIDEO;
        let options = this._dsCallOptions(videoOption, true, extraHeaders, extraOptions);
        let uaRTCSession = this.jssipUA.call(callTo, options);
        if (options.mediaStream)
            uaRTCSession._localMediaStreamLocallyGenerated = true; // to enable jssip close the stream
        let dsSession = uaRTCSession.data.dsSession;
        dsSession._setDsEnabledSendVideo(videoOption);
        if (videoOption) {
            dsSession._setDsEnabledReceiveVideo(videoOption);
        }
        return dsSession;
    }

    dsSendMessage(to, body, contentType = 'text/plain') {
        DinstarUA.dsLog(`DS: dsSendMessage to: ${to} "${body}"`);
        return new Promise((resolve, reject) => {
            let options = {
                contentType: contentType,
                eventHandlers: { succeeded: (e) => resolve(e), failed: (e) => reject(e) }
            }
            this.jssipUA.sendMessage(to, body, options);
        });
    }


    static isScreenSharingSupported() {
        return DinstarUA.ua.webrtcapi.hasDsDisplayMedia();
    }

    enableScreenSharing() {
        DinstarUA.dsLog('DS: enableScreenSharing()');
        if (!DinstarUA.isScreenSharingSupported()) {
            DinstarUA.dsLog('DS: openScreenSharing: screen sharing is not supported in the browser');
            return Promise.reject('Screen sharing is not supported');
        }
        return DinstarUA.ua.webrtcapi.getDsDisplayMedia()
            .then(stream => {
                return stream;
            })
            .catch(e => {
                DinstarUA.dsLog('DS: enableScreenSharing() error', e);
                throw e;
            });
    }

    disableScreenSharing(displayStream) {
        DinstarUA.dsLog('DS: disableScreenSharing()');
        if (displayStream) {
            let tracks = displayStream.getVideoTracks();
            if (tracks.length === 0)
                return;
            let track = tracks[0];
            if (track.readyState === 'live') {
                track.stop();
                track.dispatchEvent(new Event("ended"));
            }
        }
    }

    setDsNetworkPriority(p) {
        DinstarUA.dsLog(`DS: setDsNetworkPriority ${p}`);
        const networkPriorityType = ['high', 'medium', 'low', 'very-low'];
        if (p !== undefined && networkPriorityType.indexOf(p) === -1) {
            throw 'setDsNetworkPriority: illegal value';
        }
        this.networkPriority = p;
    }

    dsSubscribe(...args) {
        return this.jssipUA.subscribe(...args);
    }

    dsNotify(...args) {
        return this.jssipUA.notify(...args);
    }

    /**
     * Experimental JsSIP extension: add additional SIP credential.
     * Can be used if SUBSCRIBE authentication is different from REGISTER
     * Add credentials before call phone.init();
     */
    addDsCredential(credential) {
        if (!credential.realm || !credential.password || !credential.username)
            throw 'wrong credential structure';
        this.credentials.push(credential);
    }

    dsVersion() {
        return '1.23.0';
    }

    getDsBrowserName() {
        return this.browserName;
    }

    getDsBrowser() {
        return this.browser;
    }

    getDsBrowserVersion() {
        return this.browserVersion;
    }

    getDsEnableAddVideo() {
        return this.enableAddVideo;
    }

    getDsAccount() {
        return this.account;
    }

    getDsRegisterExtraHeaders() {
        return this.registerExtraHeaders;
    }

    getDsNumberOfSBC() {
        return this.jssipUA.getNumberOfSBC();
    }

    getDsServerAddress() {
        if (this.wsSocket === null)
            return null;
        let url = this.wsSocket.url;
        if (url.endsWith('/'))
            url = url.slice(0, -1);
        return url;
    }


    setDsOAuthToken(token, useInInvite = true) {
        this.oauthToken = token;
        this.oauthTokenUseInInvite = useInInvite;
        this.setDsRegisterExtraHeaders(this.registerExtraHeaders);
    }

    setDsUserAgent(name) {
        this.userAgent = name;
    }

    /* Set audio or video constraints for the browser.
     * type: 'audio' or 'video'
     */
    setDsConstraints(browser, type, value) {
        DinstarUA.dsLog(`DS: setDsConstraints ${browser} ${type}  ${JSON.stringify(value)}`);
        if (this.constraints[browser] === undefined)
            throw 'Unsupported browser: ' + browser;
        if (this.constraints[browser][type] === undefined)
            throw 'Wrong type: ' + type;
        this.constraints[browser][type] = value;
    }

    /*
     * Set constraints for set of browsers
     */
    setDsBrowsersConstraints(arg) {
        for (let key of Object.keys(arg)) {
            let browser = arg[key];
            if (browser.audio !== undefined)
                this.setDsConstraints(key, 'audio', browser.audio);
            if (browser.video !== undefined)
                this.setDsConstraints(key, 'video', browser.video);
        }
    }

    setDsServerConfig(serverAddresses, serverDomain, iceServers = []) {
        DinstarUA.dsLog(`DS: setDsServerConfig() ${JSON.stringify(this.serverConfig)}`);
        this.serverConfig = {
            addresses: serverAddresses,
            domain: serverDomain,
            iceServers: this._convertIceList(iceServers)
        };
    }

    setDsReconnectIntervals(minSeconds, maxSeconds) {
        DinstarUA.dsLog(`DS: setDsReconnectIntervals min=${minSeconds} max=${maxSeconds}`);
        this.reconnectMin = minSeconds;
        this.reconnectMax = maxSeconds;
    }

    setDsAccount(user, displayName, password, authUser) {
        if (displayName === undefined || displayName === null || displayName.length === 0)
            displayName = undefined;
        if (authUser === undefined || authUser === null || authUser.length === 0)
            authUser = user;
        let a = this.account;
        a.user = user;
        a.displayName = displayName;
        a.password = password;
        a.authUser = authUser;
    }

    setDsRegisterExpires(seconds) {
        DinstarUA.dsLog(`DS: setDsRegisterExpires=${seconds}`);
        this.account.registerExpires = seconds;

    }

    setDsUseSessionTimer(use) {
        DinstarUA.dsLog(`DS: setDsUseSessionTimer=${use}`);
        this.account.useSessionTimer = use;
    }

    // null value means use default (see value set in constructor for dtmfDuration, dtmtInterToneGap, dtmfSendDelay).
    setDsDtmfOptions(useWebRTC, duration = null, interToneGap = null) {
        DinstarUA.dsLog(`DS: setDsDtmfOptions useWebRTC=${useWebRTC} duration=${duration} interToneGap=${interToneGap}`);
        this.dtmfUseWebRTC = useWebRTC;
        if (duration !== null)
            this.dtmfDuration = duration;
        if (interToneGap !== null)
            this.dtmfInterToneGap = interToneGap;
    }

    setDsEnableAddVideo(enable) {
        DinstarUA.dsLog(`DS: setDsEnableAddVideo=${enable}`);
        this.enableAddVideo = enable;
    }

    setDsAcLogger(loggerFunction) {
        DinstarUA.dsLog = loggerFunction;
    }

    setDsJsSipLogger(loggerFunction) {
        DinstarUA.jssipLog = loggerFunction;
    }

    setDsModes(modes = {}) {
        DinstarUA.dsLog(`DS: setDsModes() ${JSON.stringify(modes)}`);

        function undef(v, m) {
            return typeof v === 'number' && v <= m ? undefined : v;
        }

        Object.assign(this.modes, modes);
        let m = this.modes;
        m.sbc_ha_pairs_mode = undef(m.sbc_ha_pairs_mode, 0);
        m.chrome_rtp_timeout_fix = undef(m.chrome_rtp_timeout_fix, 0);
    }

    /*
     *  Extra SIP headers.
     *  For example: ['X-Location: Haifa', 'X-Attraction: Bahai Gardens']
     */
    setDsRegisterExtraHeaders(extraHeaders) {
        this.registerExtraHeaders = extraHeaders;
        if (this.jssipUA) {
            let headers = extraHeaders !== null ? extraHeaders : [];
            if (this.oauthToken !== null) {
                headers = headers.slice();
                headers.push(`Authorization: Bearer ${this.oauthToken}`);
            }
            this.jssipUA.registrator().setExtraHeaders(headers);
        }
    }

    /*
     * websocket keep-alive ping/pong with SBC
    */
    setDsWebSocketKeepAlive(pingInterval, pongTimeout = true, timerThrottlingBestEffort = true, pongReport = 0, pongDist = false) {
        DinstarUA.dsLog(`DS: setDsWebSocketKeepAlive pingInterval=${pingInterval} pongTimeout=${pongTimeout}`
            + ` timerThrottlingBestEffort=${JSON.stringify(timerThrottlingBestEffort)} pongReport=${pongReport} pongDist=${pongDist}`);
        if (typeof pingInterval !== 'number' || typeof pongTimeout !== 'boolean')
            throw 'setDsWebSocketKeepAlive: wrong type of 1st or 2nd argument';
        this.wsPingMs = this.wsOrigPingMs = pingInterval * 1000;
        this.wsPongTimeout = pongTimeout;
        this.wsPongReport = pongReport;
        this.wsPongDist = pongDist;
        this.wsPongReportCounter = 0;
        this.wsIsThrottling = false;
        let params;
        if (timerThrottlingBestEffort === true)
            params = { log: 0, chrome: { interval: 1, visibility: true, call: true, log: 1 } };
        else if (timerThrottlingBestEffort === false)
            params = { log: 0 };
        else
            params = timerThrottlingBestEffort;

        let p = params[this.browser];
        this.wsThrottlingPingMs = p && p.interval !== undefined ? p.interval * 1000 : 0;
        this.wsVisibility = p && p.visibility !== undefined ? p.visibility : false;
        this.wsCall = p && p.call !== undefined ? p.call : false;
        this.wsLog = p && p.log !== undefined ? p.log : params.log;

        this.wsPongDelays = new Array(this.wsPongReport > 0 ? this.wsPongReport : 50);
        this.wsPongDelaysIx = 0;
        if (this.wsOrigPingMs !== 0 && this.wsThrottlingPingMs !== 0 && this.wsVisibility)
            document.addEventListener('visibilitychange', this._onVisibilityChange.bind(this));
    }

    static getSessionStatusName(status) {
        switch (status) {
            case 0:
                return 'NULL (0)';
            case 1:
                return 'INVITE_SENT (1)';
            case 2:
                return '1XX_RECEIVED (2)';
            case 3:
                return 'INVITE_RECEIVED (3)';
            case 4:
                return 'WAITING_FOR_ANSWER (4)';
            case 5:
                return 'ANSWERED (5)';
            case 6:
                return 'WAITING_FOR_ACK (6)';
            case 7:
                return 'CANCELED (7)';
            case 8:
                return 'TERMINATED (8)';
            case 9:
                return 'CONFIRMED (9)';
            default:
                return 'Unknown (' + status + ')';
        }
    }


    _pingLog() {
        return ` (ping=${this.wsPingMs / 1000} sec)`;
    }

    _visibilityLog(changed) {
        let m = 'DS: keep-alive: Page is ' + (document.hidden ? 'hidden' : 'visible');
        if (document.hidden) {
            if (this.wsCall)
                m += ', ' + (this.activeCalls === 0 ? 'no active call' : 'active call');
            m += ' and ' + (this.wsIsThrottling ? 'was' : 'was not') + ' trottling';
        }
        if (changed)
            m += ` (ping=${this.wsPingMs / 1000} sec)`;
        DinstarUA.dsLog(m);
    }

    _activeCallsLog(changed) {
        let m = `DS: keep-alive: ${this.activeCalls === 0 ? 'Call ended' : 'Call started'}`;
        if (this.activeCalls === 0) {
            if (this.wsVisibility)
                m += ', page is ' + (document.hidden ? 'hidden' : 'visible');
            else
                m += ', page visibility is ignored';
            m += ' and ' + (this.wsIsThrottling ? 'was' : 'was not') + ' trottling';
        }
        if (changed)
            m += ` (ping=${this.wsPingMs / 1000} sec)`;
        DinstarUA.dsLog(m);
    }

    _onActiveCallsChange(n) {
        this.activeCalls += n;
        if (!this.wsCall || this.wsPingMs === 0 || this.wsThrottlingPingMs === 0)
            return;
        if (this.activeCalls < 0)
            DinstarUA.dsLog('Warning: keep-alive: activeCalls < 0');
        if (this.activeCalls === 0) {  // open call -> no call
            if ((!this.wsVisibility || document.hidden) && this.wsIsThrottling && this.wsPingMs < this.wsThrottlingPingMs) {
                this.wsPingMs = this.wsThrottlingPingMs;
                this._activeCallsLog(true);
                return;
            }
            if (this.wsLog >= 2)
                this._activeCallsLog(false);
        } else if (this.activeCalls === 1 && n > 0) {  // no call -> open call
            if (this.wsPingMs > this.wsOrigPingMs) {
                this.wsPingMs = this.wsOrigPingMs;
                this._activeCallsLog(true);
                return;
            }
            if (this.wsLog >= 2)
                this._activeCallsLog(false);
        }
    }

    _onVisibilityChange() {
        if (!this.wsVisibility || this.wsPingMs === 0 || this.wsThrottlingPingMs === 0)
            return;
        if (document.hidden) {
            if ((this.wsCall && this.activeCalls === 0) && this.wsIsThrottling && this.wsPingMs < this.wsThrottlingPingMs) {
                this.wsPingMs = this.wsThrottlingPingMs;
                this._visibilityLog(true);
                return;
            }
            if (this.wsLog >= 2)
                this._visibilityLog(false);
        } else {
            if (this.wsPingMs > this.wsOrigPingMs) {
                this.wsPingMs = this.wsOrigPingMs;
                this._visibilityLog(true);
                return;
            }
            if (this.wsLog >= 2)
                this._visibilityLog(false);
        }
    }

    _onMessageHook(arg) {
        if (arg.data === '\r\n') {
            this._onPong();
        } else {
            this.wsOnMessage(arg);
        }
    }

    _onPong() {
        this.wsPongReceived = true;
        if (this.wsPongSupported === null) {
            DinstarUA.dsLog('DS: keep-alive: Server supports CRLF pong');
            this.wsPongSupported = true;
        }
        let delay;
        if (this.wsPongTimeoutTime !== null) {
            delay = Date.now() - this.wsPongTimeoutTime;
            this.wsPongTimeoutTime = null;
            DinstarUA.dsLog(`DS: keep-alive: Received pong that exceeded the timeout, delay=${delay}`);
        } else {
            delay = Date.now() - this.wsPingTime;
        }

        // Reset the ping timer from a networking callback to avoid Chrome timer throttling from causing timers to run once a minute
        let nextPing = this.wsPingMs - delay;
        if (nextPing < 0) {
            DinstarUA.dsLog(`DS: nextPing calculated to ${nextPing}ms, so resetting to 0ms.`);
            nextPing = 0;
        }
        if (this.wsPingJob !== null) {
            clearTimeout(this.wsPingJob);
        }
        this.wsPingJob = setTimeout(this._sendPing.bind(this), nextPing);

        // Save pong delays statistics.
        this.wsPongDelays[this.wsPongDelaysIx] = delay;
        this.wsPongDelaysIx = this.wsPongDelaysIx + 1;
        if (this.wsPongDelaysIx === this.wsPongDelays.length)
            this.wsPongDelaysIx = 0;
        if (this.wsPongReport > 0)
            this.wsPongReportCounter++;
    }

    _onPongTimeout(pingMs) {
        DinstarUA.dsLog(`DS: keep-alive: Pong timeout (not received within ${pingMs / 1000} seconds)`);
        DinstarUA.dsLog(`DS: keep-alive: Previous pongs statistics: ${this._createPongReport(true)}`);
        if (this.wsPongTimeout) {
            DinstarUA.dsLog('DS: keep-alive: Close websocket connection');
            this._stopWsKeepAlive();
            try {
                this.wsSocket.close();
            } catch (e) {
                DinstarUA.dsLog('DS: Close websocket error', e);
            }
        } else {
            DinstarUA.dsLog(`DS: keep-alive: Warning: websocket is not closed, because pongTimeout=false`);
        }
    }

    _sendPing() {
        try {
            let now = Date.now();
            if (this.wsPingTime !== null) {
                let delay = now - this.wsNextPingTime;
                if (this.wsLog >= 3)
                    DinstarUA.dsLog(`DS: keep-alive: timer deviation (ms): ${delay}`);
                let pingMs = this.wsPingMs;
                if (Math.abs(delay) >= 10000) {
                    if (this.wsLog > 0 || !this.wsIsThrottling) {
                        DinstarUA.dsLog(`DS: keep-alive detected timer throttling: ${Math.round(delay / 1000)} seconds ${delay > 0 ? 'later' : 'earlier'}`);
                        if (this.wsLog === 0)
                            DinstarUA.dsLog('DS: keep-alive: The next timer throttling will not be shown in the logs, because log==0');
                    }
                    this.wsIsThrottling = true;
                    if (this.wsPingMs < this.wsThrottlingPingMs) {
                        this.wsPingMs = this.wsThrottlingPingMs;
                        DinstarUA.dsLog(`DS: keep-alive: ping interval increased ${this._pingLog()}`);
                    }
                }
                if (this.wsPongSupported === null && !this.wsPongReceived) {
                    DinstarUA.dsLog('DS: keep-alive: Server does not support CRLF pong.');
                    this.wsPongSupported = false;
                }
                if (this.wsPongSupported && !this.wsPongReceived && this.wsPongTimeoutTime === null) {
                    this._onPongTimeout(pingMs);
                    if (this.wsPongTimeout)
                        return;
                    this.wsPongTimeoutTime = this.wsPingTime;
                }
            }
            this.wsPingTime = now;
            this.wsNextPingTime = this.wsPingTime + this.wsPingMs;
            this.wsPongReceived = false;
            if (this.wsSocket.readyState === WebSocket.OPEN) {
                //DinstarUA.dsLog('DS: send ping');
                this.wsSocket.send('\r\n\r\n');
            } else {
                DinstarUA.dsLog(`DS: keep-alive: Warning: Cannot send Ping, websocket state=${this.wsSocket.readyState}`);
            }
            this.wsPingJob = setTimeout(this._sendPing.bind(this), this.wsPingMs);
            if (this.wsPongReport > 0 && this.wsPongReportCounter >= this.wsPongReport) {
                this.wsPongReportCounter = 0;
                DinstarUA.dsLog(`DS: keep-alive: Pong statistics: ${this._createPongReport(this.wsPongDist)}`);
            }
        } catch (e) {
            DinstarUA.dsLog('DS: keep-alive: send ping error', e);
        }
    }

    _startWsKeepAlive(websocket) {
        this.wsSocket = websocket;
        if (this.wsPingMs === 0)
            return;
        this.wsOnMessage = websocket.onmessage;
        websocket.onmessage = this._onMessageHook.bind(this);
        this._stopWsKeepAlive();
        this.wsPingTime = null;
        this.wsPingJob = setTimeout(this._sendPing.bind(this), this.wsPingMs);
    }

    _stopWsKeepAlive() {
        if (this.wsPingJob !== null) {
            clearTimeout(this.wsPingJob);
            this.wsPingJob = null;
        }
    }

    _createPongReport(dist) {
        let dval;
        let dstr = '';
        let dover = false;
        let min = 1000000;
        let max = 0;
        if (dist)
            dval = new Array(this.wsPingMs / 1000 * 4).fill(0);
        let pongs = 0;
        for (let ix = 0; ix < this.wsPongDelays.length; ix++) {
            let delay = this.wsPongDelays[ix];
            if (delay === undefined)
                continue;
            pongs++;
            if (delay < min)
                min = delay;
            if (delay > max)
                max = delay;
            if (dist) {
                let n = Math.floor(delay / 250);
                if (n >= dval.length) {
                    n = dval.length - 1;
                    dover = true;
                }
                dval[n]++;
            }
        }
        if (dist) {
            dstr = '\r\npongs distribution (1/4 second step): ';
            for (let i = 0; i < dval.length; i++) {
                dstr += dval[i].toString();
                if (i !== dval.length - 1)
                    dstr += (i + 1) % 4 === 0 ? ',' : ' ';
            }
            if (dover)
                dstr += ' (+)';
        }
        return `pongs=${pongs} delay=${min}..${max} ms${dstr}`;
    }

    // end of ping/pong keep-alive

    // Catch some JsSIP events, and call corresponding API callbacks.
    _setDsUACallbacks() {
        this.jssipUA.on('disconnected', () => {
            this._stopWsKeepAlive();
            DinstarUA.dsLog('DS>>: loginStateChanged: isLogin=false "disconnected"');
            this.listeners.loginStateChanged(false, 'disconnected', null);
        });

        this.jssipUA.on('connected', (e) => {
            DinstarUA.dsLog('DS>>: loginStateChanged: isLogin=false "connected"');
            this._startWsKeepAlive(e.socket.socket._ws);
            this.listeners.loginStateChanged(false, 'connected', null);
        });

        this.jssipUA.on('unregistered', (e) => {
            DinstarUA.dsLog('DS>>: loginStateChanged: isLogin=false "logout"');
            this.listeners.loginStateChanged(false, 'logout', e.response);
        });

        this.jssipUA.on('registered', (e) => {
            DinstarUA.dsLog('DS>>: loginStateChanged: isLogin=true "login"');
            this.listeners.loginStateChanged(true, 'login', e.response);
        });

        this.jssipUA.on('registrationFailed', (e) => {
            let statusCode = e.response ? e.response.status_code : 0;

            if (statusCode >= 300 && statusCode < 400) {
                let contact = e.response.parseHeader('contact');
                if (contact) {
                    let cu = contact.uri;
                    let url = 'wss://' + cu.host;
                    if (cu.port && cu.port !== 443) {
                        url += ':' + cu.port.toString();
                    }
                    DinstarUA.dsLog(`DS: registerRedirect("${url}")`);
                    if (this.jssipUA.registerRedirect(url))
                        return; // skip 'login failed' callback
                } else {
                    DinstarUA.dsLog('DS: 3xx response without "Contact" is ignored');
                }
            } else if (statusCode >= 500 && statusCode < 600 && DinstarUA.ua.modes.sbc_switch_register5xx_mode) {
                if (DinstarUA.ua.switchDsSBC(false))
                    return; // skip 'login failed', 'logout' callbacks
            }

            DinstarUA.dsLog('DS>>: loginStateChanged: isLogin=false "login failed"');
            this.listeners.loginStateChanged(false, 'login failed', e.response ? e.response : null);
        });

        if (this.listeners.incomingMessage) {
            this.jssipUA.on('newMessage', (e) => {
                if (e.originator !== 'remote')
                    return; // ignore outgoing message.
                DinstarUA.dsLog('DS>>: incomingMessage', e);
                // null, from, content-type?, body?, request
                this.listeners.incomingMessage(null, DinstarUA.ua._getFrom(e.request), DinstarUA.ua._getContentType(e.request), e.request.body, e.request);
            });
        }

        if (this.listeners.incomingNotify) {
            this.jssipUA.on('sipEvent', (e) => {
                DinstarUA.dsLog('DS>>: incoming out of dialog NOTIFY', e);
                // null, event, from, content-type? , body?, request
                let taken = this.listeners.incomingNotify(null, e.event ? e.event.event : null, DinstarUA.ua._getFrom(e.request), DinstarUA.ua._getContentType(e.request), e.request.body, e.request);
                if (!taken) {
                    e.request.reply(481);
                }
            });
        }

        if (this.listeners.incomingSubscribe) {
            this.jssipUA.on('newSubscribe', (e) => {
                let subs = e.request;
                let ev = subs.parseHeader('event');
                let accepts = subs.getHeaders('accept');
                // DinstarUA.dsLog('DS>>: incomingSubscribe', subs, ev.event, accepts);
                let code = this.listeners.incomingSubscribe(subs, ev.event, accepts);
                if (code > 0)
                    subs.reply(code);
            });
        }

        this.jssipUA.on('newRTCSession', function (e) {
            // DinstarUA.dsLog(`DS: event ${e.originator === 'remote' ? 'incoming' : 'outgoing'} "newRTCSession"`, e);
            let call = new DinstarRTCSession(e.session);
            // In-dialog incoming NOTIFY.
            // Works only in modified jssip where added the event
            call.uaRTCSession.on('sipEvent', function (e) {
                if (!DinstarUA.ua.listeners.incomingNotify)
                    return;
                let dsSession = this.data.dsSession;
                // DinstarUA.dsLog('DS>>: incoming NOTIFY', dsSession, e);
                // call?, event, from, content-type? , body?, request. return true when notify accepted.
                e.taken = DinstarUA.ua.listeners.incomingNotify(dsSession, e.event ? e.event.event : null, DinstarUA.ua._getFrom(e.request), DinstarUA.ua._getContentType(e.request), e.request.body, e.request);
            });

            call.uaRTCSession.on('newInfo', function (e) {
                if (!DinstarUA.ua.listeners.incomingInfo)
                    return;
                if (e.originator === 'local')
                    return;
                let dsSession = this.data.dsSession;
                // DinstarUA.dsLog('DS>>: incoming INFO', dsSession, e);
                // call, from, content-type? , body?, request
                DinstarUA.ua.listeners.incomingInfo(dsSession, DinstarUA.ua._getFrom(e.request), DinstarUA.ua._getContentType(e.request), e.request.body, e.request);
            });

            call.uaRTCSession.on('replaces', function (e) {
                DinstarUA.ua.replacedCall = this.data.dsSession;
                // DinstarUA.dsLog('DS>>: incoming INVITE with Replaces. This call will be replaced:', this.data.dsSession);
                e.accept();
            });

            // call.uaRTCSession.on('sdp', function (e) {
            // 	if (e.type === "offer") {
            // 		let index = e.sdp.indexOf('a=group:BUNDLE');
            // 		if (index != -1){
            // 			 let datasdp = e.sdp.slice(index);
            // 			 datasdp = datasdp.slice(0, datasdp.indexOf('\r\n'))
            // 			 e.sdp = e.sdp.replace('\r\n' + datasdp, '');
            // 		}
            // 	}
            // 	//if (e.sdp.indexOf('a=setup:actpass') != -1) {
            // 	//	e.sdp = e.sdp.replace('a=setup:actpass', 'a=setup:actpass\r\na=mid:0');
            // 	//	}
            // 	//	if (e.sdp.indexOf('a=setup:active') != -1) {
            // 	//		e.sdp = e.sdp.replace('a=setup:active', 'a=setup:active\r\na=mid:0');
            // 	//	}
            //     DinstarUA.ua._sdpChecking(this, e);
            // });

            call.uaRTCSession.on('sdp', function (e) {
                if (e.type === "offer") {
                    let index = e.sdp.indexOf('a=group:BUNDLE');
                    if (index != -1) {
                        let datasdp = e.sdp.slice(index);
                        datasdp = datasdp.slice(0, datasdp.indexOf('\r\n'))
                        e.sdp = e.sdp.replace('\r\n' + datasdp, '');
                    }
                }
                if (e.originator === 'remote' && e.type === "answer" && call.uaRTCSession._direction == "incoming") {
                    let index = e.sdp.lastIndexOf('a=setup:active');
                    if (index != -1) {
                        e.sdp = e.sdp.replaceAll('a=setup:active', 'a=setup:passive');
                    }
                }
                DinstarUA.ua._sdpChecking(this, e);
            });

            call.uaRTCSession.on('connecting', function () {
            });

            call.uaRTCSession.on('reinvite', function (e) {
                if (!DinstarUA.ua.listeners.callIncomingReinvite)
                    return;
                let dsSession = this.data.dsSession;
                DinstarUA.dsLog('DS>>: callIncomingReinvite start');
                DinstarUA.ua.listeners.callIncomingReinvite(dsSession, true, e.request);
                e.callback = function () {
                    DinstarUA.dsLog('DS>>: callIncomingIncomingReinvite end');
                    DinstarUA.ua.listeners.callIncomingReinvite(dsSession, false, null);
                }
            });

            call.uaRTCSession.on('hold', function (e) {
                let dsSession = this.data.dsSession;
                let isRemote = e.originator === 'remote';
                // DinstarUA.dsLog(`DS>>: callHoldStateChanged isHold=true isRemote=${isRemote} session:`, dsSession);
                DinstarUA.ua.listeners.callHoldStateChanged(dsSession, true, isRemote);
            });

            call.uaRTCSession.on('unhold', function (e) {
                let dsSession = this.data.dsSession;
                let isRemote = e.originator === 'remote';
                // DinstarUA.dsLog(`DS>>: callHoldStateChanged isHold=false isRemote=${isRemote} session:`, dsSession);
                DinstarUA.ua.listeners.callHoldStateChanged(dsSession, false, isRemote);
            });

            call.uaRTCSession.on('progress', function (e) {
                if (e.originator === 'remote') {
                    let dsSession = this.data.dsSession;
                    // DinstarUA.dsLog('DS>>: outgoingCallProgress', dsSession);
                    DinstarUA.ua.listeners.outgoingCallProgress(dsSession, e.response);
                }
            });

            call.uaRTCSession.on('failed', function (e) {
                let dsSession = this.data.dsSession;
                let contact = null;
                if (e.cause === 'Redirected' && e.message && e.message.headers) {
                    let nameAddress = e.message.parseHeader('Contact');
                    if (nameAddress) {
                        contact = nameAddress.uri.toString();
                    }
                }

                DinstarUA.ua.record.localRecorder.stop();
                DinstarUA.ua.record.remoteRecorder.stop();
                DinstarUA.ua._releaseAudioContextResources();

                // DinstarUA.dsLog('DS>>: callTerminated (failed)', dsSession, e.cause, contact);
                DinstarUA.ua.listeners.callTerminated(dsSession, e.message, e.cause, contact);

                this._request.transaction = null
                this._request = null
                DinstarUA.ua._removeAllListeners(call.uaRTCSession);
                call.uaRTCSession._connection = null;
                call.uaRTCSession = null;
                this.data.dsSession = null;
            });

            call.uaRTCSession.on('accepted', function (e) {
                let dsSession = this.data.dsSession;
                dsSession.data['_accepted'] = true; // means sent or received OK
                if (e.originator === 'remote') { // Outgoing call
                    dsSession.data['_ok_response'] = e.response;
                } else {
                    for (let t of this.connection.getTransceivers()) {
                        if (t.sender !== null) {
                            t.sender.transport.addEventListener("statechange", function () {
                                if (t.sender.transport.state == "connected") {
                                    let okResponse = dsSession.data['_ok_response']
                                    delete dsSession.data['_ok_response'];
                                    let cause = 'ACK received';
                                    DinstarUA.ua.listeners.callConfirmed(dsSession, okResponse, cause);
                                    DinstarUA.ua._audioRecord(dsSession)
                                }
                            })
                        }
                    }
                }
            });

            // Remove listener that close replaced session when replaces confirmed
            if (e.originator === 'remote' && DinstarUA.ua.replacedCall !== null)
                call.uaRTCSession.removeAllListeners('confirmed');

            call.uaRTCSession.on('confirmed', function (e) {
                let dsSession = this.data.dsSession;
                let okResponse = null;
                let cause;
                if (e.originator === 'local') {
                    if ('_ok_response' in dsSession.data) {
                        okResponse = dsSession.data['_ok_response'];
                        delete dsSession.data['_ok_response'];
                        cause = 'ACK sent';
                    } else {
                        cause = 'ACK received';
                    }
                    DinstarUA.ua.listeners.callConfirmed(dsSession, okResponse, cause);
                    DinstarUA.ua._audioRecord(dsSession)
                }
                // Video call /audio answer, no sound on answer side issue. Firefox workaround
                if (call.data['_video_call_audio_answer_firefox']) {
                    call.data['_video_call_audio_answer_firefox'] = false;
                    DinstarUA.dsLog('DS: [video call/audio answer] Firefox workaround. Send re-INVITE');
                    call.dsSendReInvite({ showStreams: true });
                }
                // DinstarUA.dsLog('DS>>: callConfirmed', dsSession, cause);
                DinstarUA.ua._onActiveCallsChange.call(DinstarUA.ua, 1);
            });

            call.uaRTCSession.on('ended', function (e) {
                let dsSession = this.data.dsSession;
                if (dsSession.data['_screenSharing']) {
                    dsSession._dsOnEndedScreenSharing.call(dsSession, 'call terminated');
                }

                DinstarUA.ua.record.localRecorder.stop();
                DinstarUA.ua.record.remoteRecorder.stop();
                DinstarUA.ua._releaseAudioContextResources();

                // DinstarUA.dsLog('DS>>: callTerminated (ended)', dsSession, e.cause);
                DinstarUA.ua._onActiveCallsChange.call(DinstarUA.ua, -1);
                DinstarUA.ua.listeners.callTerminated(dsSession, e.message, e.cause);

                this._request.transaction = null
                this._request = null
                DinstarUA.ua._removeAllListeners(call.uaRTCSession);
                call.uaRTCSession._connection = null;
                call.uaRTCSession = null;
                this.data.dsSession = null;
            });

            call.uaRTCSession.on('refer', function (e) {
                if (!DinstarUA.ua.listeners.transfereeCreatedCall) {
                    DinstarUA.dsLog('DS>>: incoming REFER rejected, because transfereeCreatedCall is not set');
                    e.reject();
                } else {
                    let dsSession = this.data.dsSession;
                    let accept;
                    if (DinstarUA.ua.listeners.transfereeRefer) {
                        accept = DinstarUA.ua.listeners.transfereeRefer(dsSession, e.request);
                    } else {
                        accept = true;
                    }
                    if (accept) {
                        DinstarUA.dsLog('DS>>: incoming REFER accepted');
                        // Set new call video according current call
                        let sendVideo;
                        if (dsSession.isScreenSharing()) {
                            sendVideo = dsSession.doesScreenSharingReplaceCamera();
                        } else {
                            sendVideo = dsSession.hasDsSendVideo();
                        }
                        let options = DinstarUA.ua._dsCallOptions(sendVideo, true);
                        e.accept((e) => {
                            e.data['_created_by_refer'] = dsSession;
                        }, options);
                    } else {
                        DinstarUA.dsLog('DS>>: incoming REFER rejected');
                        e.reject();
                    }
                }
            });

            // Set the call flag according phone setting.
            call._setDsEnabledReceiveVideo(DinstarUA.ua.enableAddVideo);

            // If connection is already exists set listener.
            // otherwise wait until connection will be created.
            if (call.uaRTCSession.connection) {
                DinstarUA.ua._setConnectionListener(call);
                DinstarUA.dsLog('DS: connection exists, set "track" listener');
            } else {
                DinstarUA.dsLog('DS: peer connection does not exist, wait creation');
                call.uaRTCSession.on('peerconnection', () => {
                    DinstarUA.ua._setConnectionListener(call);
                    DinstarUA.dsLog('DS: [event connection] connection created, set "track" listener');
                });
            }

            let remote;
            if (e.originator === 'remote') {
                remote = e.request.from;
            } else {
                remote = e.request.to;
            }

            // set call data
            call.data['_user'] = remote.uri.user;
            call.data['_host'] = remote.uri.host;
            call.data['_display_name'] = remote.display_name; // optional
            call.data['_create_time'] = new Date();

            if (e.originator === 'remote') {
                let replacedCall = null;
                if (DinstarUA.ua.replacedCall !== null) {
                    replacedCall = DinstarUA.ua.replacedCall;
                    DinstarUA.ua.replacedCall = null;
                }

                // Incoming call. Set video flags according m=video in SDP.
                let send, recv, hasSDP;
                if (e.request.body) {
                    hasSDP = true;
                    let sdp = new DinstarSDP(e.request.body);
                    [send, recv] = sdp.getDsMediaDirection('video', true);
                } else {
                    hasSDP = false;
                    call.data['_incoming_invite_without_sdp'] = true;
                    send = recv = true; // to enable answer with or without video.
                    DinstarUA.dsLog('DS: warning incoming INVITE without SDP');
                }
                call._setVideoState(send, recv);

                // DinstarUA.dsLog(`DS>>: incomingCall ${call.hasDsVideo() ? 'video' : 'audio'} from "${call.data._display_name}" ${call.data._user}`, call, replacedCall);
                DinstarUA.ua.listeners.incomingCall(call, e.request, replacedCall, hasSDP);
            } else { // e.originator === 'local'
                if (call.uaRTCSession.data['_created_by_refer']) {
                    DinstarUA.dsLog('DS>>: outgoing call created by REFER');
                    call.data['_created_by_refer'] = call.uaRTCSession.data['_created_by_refer'];
                    DinstarUA.ua.listeners.transfereeCreatedCall(call);
                } else {
                    DinstarUA.dsLog('DS>>: outgoing call created by phone.call()');
                }
            }
        });
    }

    _removeAllListeners(call) {
        let events = call._events;
        var keys = Object.keys(events);
        var key, i;
        for (i = 0; i < keys.length; ++i) {
            key = keys[i];
            if (key === 'removeListener') continue;
            call.removeAllListeners(key);
        }
        call.removeAllListeners('removeListener');
        // DinstarUA.dsLog('DS>>: removeAllListeners')
        call._events = Object.create(null);
        call._eventsCount = 0;
    }

    _audioRecord(call) {
        if (DinstarUA.ua.record.isRecordAudio) {
            DinstarUA.ua.record.localRecorder.logger = console.log;
            DinstarUA.ua.record.remoteRecorder.logger = console.log;
            const callee = call.uaRTCSession._remote_identity._uri._user;
            const caller = call.uaRTCSession._local_identity._uri._user;
            const timeStr = new Date().toISOString().replace(/[:T-]/g, '-').substring(0, 19);
            let isRecordSpecifiedDurationAudio = DinstarUA.ua.isRecordSpecifiedDurationAudio()
            let recordSpecifiedDuration = DinstarUA.ua.getRecordSpecifiedDuration()
            //本地端语音录音和下载
            if (DinstarUA.ua.record.localRecorder.isRecording()) {
                DinstarUA.dsLog('already started');
            } else {
                let localStream = call.getDsRTCLocalStream()
                DinstarUA.ua.record.localRecorder.recordStream(localStream).then(blob => {
                    if (DinstarUA.ua.record.fileSystemDirectoryHandle) {
                        DinstarUA.ua._saveFile(blob, `${caller}_${callee}-${timeStr}-local.webm`);
                    } else {
                        DinstarUA.ua._recordAndDownload(blob, `${caller}_${callee}-${timeStr}-local.webm`);
                    }
                });
                if (isRecordSpecifiedDurationAudio && recordSpecifiedDuration > 0) {
                    setTimeout(function () {
                        DinstarUA.ua.record.localRecorder.stop();
                        DinstarUA.ua.record.remoteRecorder.stop();
                    }, recordSpecifiedDuration * 1000)
                }
            }
            //远端语音录音和下载
            if (DinstarUA.ua.record.remoteRecorder.isRecording()) {
                DinstarUA.dsLog('already started');
            } else {
                let remoteStream = call.getDsRTCRemoteStream()
                DinstarUA.ua.record.remoteRecorder.recordStream(remoteStream).then(blob => {
                    if (DinstarUA.ua.record.fileSystemDirectoryHandle) {
                        DinstarUA.ua._saveFile(blob, `${caller}_${callee}-${timeStr}-remote.webm`);
                    } else {
                        DinstarUA.ua._recordAndDownload(blob, `${caller}_${callee}-${timeStr}-remote.webm`);
                    }
                });
                if (isRecordSpecifiedDurationAudio && recordSpecifiedDuration > 0) {
                    setTimeout(function () {
                        DinstarUA.ua.record.localRecorder.stop();
                        DinstarUA.ua.record.remoteRecorder.stop();
                    }, recordSpecifiedDuration * 1000)
                }
            }
        }
    }

    _saveFile(blob, fileName) {
        DinstarUA.ua.record.currentFileNames.push(fileName)
        if (DinstarUA.ua.record.currentFileNames.length > DinstarUA.ua.record.limitMaxNum * 2) {
            var oldName = DinstarUA.ua.record.currentFileNames[0]
            DinstarUA.ua.record.currentFileNames.shift();
            DinstarUA.ua.record.fileSystemDirectoryHandle.removeEntry(oldName).then(() => {
                DinstarUA.ua.record.fileSystemDirectoryHandle.getFileHandle(fileName, { create: true }).then((fileHandle) => {
                    fileHandle.createWritable().then((writableStream) => {
                        writableStream.write(blob).finally(() => {
                            writableStream.close();
                        })
                    })
                })
            })
        } else {
            DinstarUA.ua.record.fileSystemDirectoryHandle.getFileHandle(fileName, { create: true }).then((fileHandle) => {
                fileHandle.createWritable().then((writableStream) => {
                    writableStream.write(blob).finally(() => {
                        writableStream.close();
                    })

                })
            })
        }
    }


    _recordAndDownload(blob, fileName) {
        // 创建一个指向Blob的URL
        var url = URL.createObjectURL(blob);
        // 创建一个a标签用于下载
        var downloadLink = document.createElement('a');
        downloadLink.href = url;
        downloadLink.download = fileName;
        document.body.appendChild(downloadLink);
        downloadLink.click();
        // 清理并移除元素
        document.body.removeChild(downloadLink);
        window.URL.revokeObjectURL(url);
    }

    _getFrom(msg) {
        return {
            user: msg.from.uri.user,
            host: msg.from.uri.host,
            displayName: msg.from.display_name ? msg.from.display_name : null
        };
    }

    _getContentType(msg) {
        let ct = msg.headers['Content-Type'];
        return (ct && ct.length > 0) ? ct[0].parsed : null;
    }

    _setConnectionListener(call) {
        DinstarUA.ua.webrtcapi.connection.addDsEventListener(call.uaRTCSession.connection, 'track', (e) => {
            // DinstarUA.dsLog(`DS>>: "track" event kind= ${e.track.kind}`, e);
            // save call remote stream
            if (e.streams.length > 0) { // if track is in stream
                let stream = e.streams[0];
                // DinstarUA.dsLog(`DS: set call remote stream id=${stream.id}`, call);
                call.data['_remoteMediaStream'] = stream;
            } else {
                DinstarUA.dsLog('DS: Warning "track" event without stream');
            }
            if (e.track.kind === 'video') {
                if (!call.hasDsEnabledReceiveVideo()) {
                    // Video call - audio answer, no sound on answer side issue. Patch for Safari.
                    if (call.data['_video_call_audio_answer_safari']) {
                        e.track.onmute = () => {
                            DinstarUA.dsLog('DS: [video call/audio answer] Safari fix. Fired video track "mute" event.  Call callShowStream');
                            e.track.onmute = null;
                            let localStream = call.getDsRTCLocalStream();
                            let remoteStream = call.getDsRTCRemoteStream();
                            // DinstarUA.dsLog('DS>>: callShowStreams', call, localStream, remoteStream);
                            DinstarUA.ua.listeners.callShowStreams(call, localStream, remoteStream);
                        }
                        DinstarUA.dsLog('DS: [video call/audio answer] Safari fix. Set video track "mute" event listener');
                        call.data['_video_call_audio_answer_safari'] = false;
                    }

                    // DinstarUA.dsLog('DS>>: event "track" video and !hasDsEnabledReceiveVideo therefore change transceiver direction.', call);
                    let vt = DinstarUA.ua.webrtcapi.connection.getDsTransceiver(call.uaRTCSession.connection, 'video');
                    if (vt !== null) {
                        let dir = call.hasDsEnabledSendVideo() ? 'sendonly' : 'inactive';
                        DinstarUA.ua.webrtcapi.transceiver.setDsDirection(vt, dir);
                    }
                }
                // No call callShowStreams() for event 'track' video, because we use the same stream for audio and video.
                // and to prevent calling callShowStreams twice and use wrong video flags.
                return;
            }
            let localStream = call.getDsRTCLocalStream();
            let remoteStream = call.getDsRTCRemoteStream();
            // DinstarUA.dsLog('DS>>: callShowStreams', call, localStream, remoteStream);
            DinstarUA.ua.listeners.callShowStreams(call, localStream, remoteStream);
        });
    }


    /**
     * Chrome WebRTC engine check if current SDP compatible with previous SDP.
     * Chrome exception is almost unreadable, e.g:
     * "Failed to set local answer sdp: Failed to set local audio description recv parameters for m-section with mid='0'"
     * The function compare current and previous remote SDP and print warnings.
     */
    _checkRemoteSdp(sdp, data) {
        try {
            if (!data.codec_map) {
                data.codec_map = {};
            }
            let mAudio = sdp.getDsMedia('audio');
            DinstarUA.ua._checkRemoteM(mAudio, data.codec_map);

            let mVideo = sdp.getDsMedia('video');
            if (mVideo) {
                DinstarUA.ua._checkRemoteM(mVideo, data.codec_map);
            }
        } catch (e) {
            DinstarUA.dsLog('DS:SDP exception', e);
        }
    }

    _checkRemoteM(m, previous) {
        // Collect current SDP information
        // pt : { rtpmap:xxx, [fmtp: yyy] }
        let current = {};

        function parse(offset, str) {
            let ix = str.indexOf(' ', offset);
            if (ix === -1)
                return ['?', '?'];
            return [str.substring(offset, ix), str.substring(ix + 1).toLowerCase()];
        }

        for (let l of m) {
            if (l.startsWith('a=rtpmap:')) {
                let [pt, rtpmap] = parse(9, l);
                if (!current[pt])
                    current[pt] = {};
                current[pt].rtpmap = rtpmap;
            } else if (l.startsWith('a=fmtp:')) {
                let [pt, fmtp] = parse(7, l);
                if (!current[pt])
                    current[pt] = {};
                current[pt].fmtp = fmtp;
            }
        }

        // DinstarUA.dsLog(`current ` + JSON.stringify(current, null, 2));
        // DinstarUA.dsLog(`previous ` + JSON.stringify(previous, null, 2));

        // Compare current SDP information with previous one.
        for (let pt of Object.keys(current)) {
            if (previous[pt]) {
                if (current[pt].rtpmap === previous[pt].rtpmap) {
                    if (current[pt].fmtp !== previous[pt].fmtp) {
                        DinstarUA.dsLog(`DS:SDP [The same payload type and codec name, different fmtp] pt=${pt} rtpmap=${current[pt].rtpmap} fmtp=${current[pt].fmtp}, previously was fmtp=${previous[pt].fmtp}`);
                    }
                } else {
                    // Check that used dynamic payload type or both rtpmat is defined.
                    if (parseInt(pt) >= 64 || (!!current[pt].rtpmap && !!previous[pt].rtpmap)) {
                        DinstarUA.dsLog(`DS:SDP [The same payload type, different codec names] pt=${pt} rtpmap=${current[pt].rtpmap}, previously was rtpmap=${previous[pt].rtpmap}`);
                    }
                }
            } else {
                let data = current[pt];
                let foundPt;
                for (let [pt1, data1] of Object.entries(previous)) {
                    if (data.rtpmap === data1.rtpmap && data.fmtp === data1.fmtp) {
                        foundPt = pt1;
                        break;
                    }
                }
                if (foundPt) {
                    let prevData = previous[foundPt];
                    if (!data.fmtp && !prevData.fmtp) {
                        DinstarUA.dsLog(`DS:SDP [The same codec name used with different payload types] pt=${pt} rtpmap=${data.rtpmap}, previously was pt=${foundPt} rtpmap=${prevData.rtpmap}`);
                    } else {
                        DinstarUA.dsLog(`DS:SDP [The same codec name used with different payload types] pt=${pt} rtpmap=${data.rtpmap} fmtp=${data.fmtp}, previously was pt=${foundPt} rtpmap=${prevData.rtpmap} fmtp=${prevData.fmtp}`);
                    }
                } else {
                    previous[pt] = data;
                }
            }
        }
    }

    _sdpChecking(uaRTCSession, e) {
        let type = e.originator + ' ' + e.type;
        let dsSession = uaRTCSession.data.dsSession;
        let sdp, send, recv;
        try {
            sdp = new DinstarSDP(e.sdp);
            [send, recv] = sdp.getDsMediaDirection('video', e.originator === 'remote');
        } catch (e) {
            DinstarUA.dsLog('DS: cannot parse SDP', e);
            return;
        }
        let initial = dsSession.data._initial;
        if (e.type === 'answer') // after 1st answer it's not initial SDP negotiation.
            dsSession.data._initial = false;

        DinstarUA.dsLog(`DS: Event "sdp" ${initial ? 'initial' : ''} ${type}   Session state:${DinstarUA.getSessionStatusName(uaRTCSession._status)}`);
        switch (type) {
            case 'remote offer':
                if (DinstarUA.ua.modes.check_remote_sdp_mode) {
                    DinstarUA.ua._checkRemoteSdp(sdp, uaRTCSession.data);
                }
                break;

            case 'remote answer':
                if (DinstarUA.ua.modes.check_remote_sdp_mode) {
                    DinstarUA.ua._checkRemoteSdp(sdp, uaRTCSession.data);
                }
                if (dsSession.isLocalHold() || dsSession.isRemoteHold())
                    break; // ignore hold re-INVITE
                dsSession._setVideoState(send, recv);
                break;

            case 'local offer':
                if (DinstarUA.ua.networkPriority) {
                    DinstarUA.ua._setSendersDscp(uaRTCSession);
                }
                break;

            case 'local answer':
                if (dsSession.isLocalHold() || dsSession.isRemoteHold())
                    break;  // ignore hold re-INVITE
                if (DinstarUA.ua.networkPriority) {
                    DinstarUA.ua._setSendersDscp(uaRTCSession);
                }
                dsSession._setVideoState(send, recv);
                break;
        }
    }

    _setSendersDscp(uaRTCSession) {
        if (DinstarUA.ua.browser !== 'chrome')
            return;
        DinstarUA.dsLog('DS: _setSendersDscp()');
        let priority = DinstarUA.ua.networkPriority;
        DinstarUA.ua._setDscp(uaRTCSession, 'audio', priority);
        DinstarUA.ua._setDscp(uaRTCSession, 'video', priority);
    }

    _setDscp(uaRTCSession, type, priority) {
        let conn = uaRTCSession.connection;
        let tr = DinstarUA.ua.webrtcapi.connection.getDsTransceiver(conn, type);
        if (!tr && type === 'video')
            return Promise.resolve(false);
        return Promise.resolve()
            .then(() => {
                let params = tr.sender.getParameters();
                if (!params)
                    throw 'getParameters returns undefined';
                let encodings = params.encodings;
                if (!encodings)
                    throw 'encodings is undefined';
                if (encodings.length === 0)
                    throw 'encodings is empty array';
                let previous = encodings[0].networkPriority;
                if (!previous)
                    throw 'networkPriority is undefined';
                if (previous === priority)
                    return true; // nothing to do.
                encodings[0].networkPriority = priority;
                return tr.sender.setParameters(params)
                    .then(() => {
                        DinstarUA.dsLog(`DS: DSCP: ${type} "${priority}"`);
                        return true;
                    });
            })
            .catch(e => {
                DinstarUA.dsLog(`DS: DSCP: ${type} error: ${e}`);
                return false;
            });
    }

    _convertIceList(ices) {
        let result = [];
        for (let entry of ices) {
            // convert short form of stun server to object
            if (typeof entry === 'string') {
                entry = { 'urls': 'stun:' + entry };
            }
            result.push(entry);
        }
        return result;
    }

    _randomToken(size) {
        let t = '';
        for (let i = 0; i < size; i++)
            t += Math.floor(Math.random() * 36).toString(36);
        return t;
    }

    _detectBrowser() {
        try {
            let ua = navigator.userAgent;
            this.browser = 'other';
            this.browserName = ua;
            this.browserVersion = 0;
            if (navigator.mozGetUserMedia) {
                this.browser = 'firefox';
                this.browserName = ua.match(/Firefox\/([.\d]+)$/)[0];
                this.browserVersion = parseInt(ua.match(/Firefox\/(\d+)\./)[1], 10);
            } else if (navigator.webkitGetUserMedia) { // Only works for secure connection.
                this.browser = 'chrome';
                this.browserName = ua.match(/Chrom(e|ium)\/([\d]+)/)[0];
                this.browserVersion = parseInt(ua.match(/Chrom(e|ium)\/(\d+)\./)[2], 10);
            } else if (window.safari) {
                this.browser = 'safari';
                this.browserName = 'Safari/' + ua.match(/Version\/([.\d]+)/)[1];
                this.browserVersion = parseInt(ua.match(/Version\/(\d+)\./)[1], 10);
            } else if (ua.indexOf('Edge/') !== -1) { // legacy Edge
                this.browser = 'other';
                this.browserName = ua.match(/Edge\/([.\d]+)/)[0];
                this.browserVersion = parseInt(ua.match(/Edge\/(\d+).(\d+)$/)[2], 10);
            }
            if (/iPad|iPhone|iPod/.test(ua)) {
                this.browser = 'ios_safari';
                this.browserName = ua;
                this.browserVersion = parseInt(ua.match(/Version\/(\d+)\./)[1], 10);
            }
        } catch (e) {
            DinstarUA.dsLog('DS: Browser detection error', e);
            this.browser = 'other';
            this.browserName = navigator.userAgent;
            this.browserVersion = 0;
        }
    }

    _dsCallOptions(sendVideo, isOutgoing, extraHeaders = null, extraOptions = null) {
        let options = {};
        if (this.browser === 'chrome' && this.networkPriority) {
            const dscpConstraint = { rtcConstraints: { optional: [{ googDscp: true }] } };
            Object.assign(options, dscpConstraint);
        }
        if (extraOptions !== null) {
            Object.assign(options, extraOptions);
        }

        // pcConfig
        if (options.pcConfig === undefined) {
            options.pcConfig = {};
        }
        options.pcConfig.iceServers = this.serverConfig.iceServers;

        // extraHeaders
        if (extraHeaders !== null) {
            extraHeaders = extraHeaders.slice();
        }
        if (this.oauthToken !== null && this.oauthTokenUseInInvite && isOutgoing) {
            if (extraHeaders === null) {
                extraHeaders = [];
            }
            extraHeaders.push('Authorization: Bearer ' + this.oauthToken);
        }
        if (extraHeaders !== null) {
            options.extraHeaders = extraHeaders;
        }
        // mediaConstraints
        options.mediaConstraints = { 'audio': this.constraints[this.browser].audio };
        if (sendVideo) {
            options.mediaConstraints.video = this.constraints[this.browser].video;
        } else {
            options.mediaConstraints.video = false
        }
        return options;
    }

    _releaseAudioContextResources() {
        try {
            if (this.audioCtx.audioDestination) {
                this.audioCtx.audioDestination.disconnect();
            }
            if (this.audioCtx.gainNode) {
                this.audioCtx.gainNode.disconnect();
            }
            if (this.audioCtx.audioSource) {
                DinstarUA.dsLog('audioCtx: release resources');
                this.audioCtx.audioSource.disconnect();
            }
            if (this.audioCtx.audioSourceStream) {
                for (let track of this.audioCtx.audioSourceStream.getTracks()) {
                    track.stop();
                }
                this.audioCtx.audioSourceStream = null
            }
            this.audioCtx.audioDestination = null;
            this.audioCtx.gainNode = null;
            this.audioCtx.audioSource = null;
        } catch (e) {
            DinstarUA.dsLog('audioCtx: release resources error', e);
        }
    }
}

class DinstarRTCSession {
    constructor(uaRTCSession) {
        this.data = {
            _create_time: null,
            _display_name: null,
            _initial: true,
            _user: null,
            _remoteMediaStream: null,
            _screenSharing: null,
            _video: {
                send: false,
                receive: false,
                enabledSend: false,
                enabledReceive: false
            },
            _wasUsedSendVideo: false
        };
        this.uaRTCSession = uaRTCSession;
        uaRTCSession.data.dsSession = this;
    }

    /**
     * videoOption = phone.AUDIO, phone.VIDEO, phone.RECVONLY_VIDEO
     * or false (=phone.AUDIO), true(=phone.VIDEO)
     */
    dsAnswer(videoOption, extraHeaders = null, extraOptions = null) {
        if (this.data['_answer_called']) {
            DinstarUA.dsLog('DS: answer() is already called. [Ignored]');
            return;
        }
        this.data['_answer_called'] = true;

        // Convert boolean value to Symbol
        if (videoOption === false)
            videoOption = DinstarUA.ua.AUDIO;
        else if (videoOption === true)
            videoOption = DinstarUA.ua.VIDEO;

        if (typeof videoOption !== 'symbol' || ![DinstarUA.ua.AUDIO, DinstarUA.ua.RECVONLY_VIDEO, DinstarUA.ua.VIDEO].includes(videoOption))
            throw 'Illegal videoOption=' + videoOption.toString();

        DinstarUA.dsLog(`DS: ${videoOption.description} answer`);

        if (!this.hasDsVideo() && (videoOption === DinstarUA.ua.RECVONLY_VIDEO || videoOption === DinstarUA.ua.VIDEO)) {
            DinstarUA.dsLog('DS: incoming INVITE without video, so answer can be only "audio"');
            videoOption = DinstarUA.ua.AUDIO;
        }

        // video call - audio answer: no sound in answer phone.
        if (this.hasDsVideo() && videoOption === DinstarUA.ua.AUDIO) {
            let ua = DinstarUA.ua;
            let vr = ua.browserVersion;
            let br = ua.browser;
            let md = ua.modes;
            if (br === 'firefox' && md.video_call_audio_answer_firefox_fix) {
                this.data['_video_call_audio_answer_firefox'] = true;
            } else if (br === 'safari' || br === 'ios_safari') {
                if ((md.video_call_audio_answer_safari_fix === true && vr < 14) || md.video_call_audio_answer_safari_fix === 'force')
                    this.data['_video_call_audio_answer_safari'] = true;
            }
        }

        // Set enabled and current send/receive video flags
        switch (videoOption) {
            case DinstarUA.ua.AUDIO:
                this._setDsEnabledSendVideo(false);
                if (this.data['_incoming_invite_without_sdp']) {
                    this._setDsEnabledReceiveVideo(DinstarUA.ua.enableAddVideo);
                } else {
                    this._setDsEnabledReceiveVideo(this.hasDsVideo() ? false : DinstarUA.ua.enableAddVideo);
                }
                this._setVideoState(false, false);
                break;
            case DinstarUA.ua.RECVONLY_VIDEO:
                this._setDsEnabledSendVideo(false);
                this._setDsEnabledReceiveVideo(true);
                this._setVideoState(false, true);
                break;
            case DinstarUA.ua.VIDEO:
                this._setDsEnabledSendVideo(true);
                this._setDsEnabledReceiveVideo(true);
                this._setVideoState(true, true);
                break;
        }

        let options = DinstarUA.ua._dsCallOptions(videoOption === DinstarUA.ua.VIDEO, false, extraHeaders, extraOptions);

        Promise.resolve()
            .then(() => {
                let audioCtx = DinstarUA.ua.audioCtx
                if (!options.mediaStream && audioCtx.audioContext && audioCtx.gainValue > 0 && audioCtx.gainTime > 0) {
                    return navigator.mediaDevices.getUserMedia(options.mediaConstraints).then((stream) => {
                        try {
                            audioCtx.gainNode = audioCtx.audioContext.createGain();
                            audioCtx.gainNode.gain.value = audioCtx.gainValue;
                            audioCtx.gainNode.gain.setValueAtTime(1.0, audioCtx.audioContext.currentTime + audioCtx.gainTime);
                            audioCtx.audioSourceStream = stream
                            audioCtx.audioSource = audioCtx.audioContext.createMediaStreamSource(audioCtx.audioSourceStream);
                            audioCtx.audioDestination = audioCtx.audioContext.createMediaStreamDestination();
                            audioCtx.audioSource.connect(audioCtx.gainNode);
                            audioCtx.gainNode.connect(audioCtx.audioDestination);
                            return new MediaStream([...stream.getVideoTracks(), ...audioCtx.audioDestination.stream.getAudioTracks()])
                        } catch (e) {
                            DinstarUA.dsLog('AudioPlayer: cannot create audioContext', e);
                            DinstarUA.ua._releaseAudioContextResources()
                        }
                    })
                } else {
                    return options.mediaStream;
                }
            })
            .then((stream) => {
                options.mediaStream = stream;
                this.uaRTCSession._localMediaStreamLocallyGenerated = true; // to enable jssip close the stream
                this.uaRTCSession.answer(options);
            })
            .catch((e) => {
                DinstarUA.dsLog('DS: getUserMedia failure', e);
                this.dsReject(488);
            });
    }

    dsReject(statusCode = 486, extraHeaders = null) {
        DinstarUA.dsLog('DS: dsReject()');
        try {
            let options = { status_code: statusCode }
            if (extraHeaders) {
                options.extraHeaders = extraHeaders;
            }
            this.uaRTCSession.terminate(options);
        } catch (e) {
            DinstarUA.dsLog('DS: call reject error:', e);
        }
    }

    dsRedirect(callTo, statusCode = 302, extraHeaders = null) {
        DinstarUA.dsLog(`DS: dsRedirect() callTo=${callTo}`);
        try {
            let contact = 'Contact: ' + DinstarUA.ua.jssipUA.normalizeTarget(callTo);
            let options = {
                status_code: statusCode,
                extraHeaders: [contact]
            };
            if (extraHeaders) {
                options.extraHeaders.push(...extraHeaders);
            }

            this.uaRTCSession.terminate(options);
        } catch (e) {
            DinstarUA.dsLog('DS: call redirect error:', e);
        }
    }

    dsHold(set) {
        DinstarUA.dsLog(`DS: dsHold(${set})`);
        return new Promise((resolve, reject) => {
            let method = set ? this.uaRTCSession.hold : this.uaRTCSession.unhold;
            let result = method.call(this.uaRTCSession, {}, () => {
                DinstarUA.dsLog('DS: hold()/unhold() is completed');
                resolve();
            });

            if (!result) {
                DinstarUA.dsLog('DS: hold()/unhold() failed');
                reject();
            }
        });
    }

    dsTerminate() {
        DinstarUA.dsLog('DS: dsTerminate()');
        try {
            this.uaRTCSession.terminate();
        } catch (e) {
            DinstarUA.dsLog('DS: call terminate error:', e);
        }
    }

    /*
    * For audio call. Start sending video
      Get user media with camera stream. Add video. Send re-INVITE with video.
      In re-INVITE can be added extra headers using options.extraHeaders.
      By default set enabled to receive video from other side.
      to disable set options.enabledReceiveVideo = false;
    */
    dsStartSendingVideo(options = {}) {
        let enabledReceiveVideo = options && options.enabledReceiveVideo !== false; // undefined | true => true
        if (this.hasDsEnabledSendVideo()) {
            DinstarUA.dsLog('DS: startSendingVideo(). Already started');
            return Promise.reject('video already started');
        }
        DinstarUA.dsLog('DS: startSendingVideo()');
        return DinstarUA.ua.webrtcapi.getDsUserMedia({ video: true })
            .catch(e => {
                DinstarUA.dsLog('DS: startSendingVideo() getUserMedia failure', e);
                throw e;
            })
            .then(videoStream => {
                // to allow JsSIP automatically stop stream after call termination.
                let videoTrack = videoStream.getVideoTracks()[0];
                let localStream = this.getDsRTCLocalStream();
                localStream.addTrack(videoTrack);
                this._setDsEnabledSendVideo(true);
                this._setDsEnabledReceiveVideo(enabledReceiveVideo);
                let wasUsedSendVideo = this.data['_wasUsedSendVideo'];
                return DinstarUA.ua.webrtcapi.connection.addDsVideo(this.getDsRTCPeerConnection(), this.getDsRTCLocalStream(), videoTrack, this.hasDsEnabledReceiveVideo(), wasUsedSendVideo)
                    .catch(e => {
                        DinstarUA.dsLog('DS: startSendingVideo(). Adding video error', e);
                        throw e;
                    });
            })
            .then(() => {
                return this._dsRenegotiate(options);
            });
    }

    /*
     *  For video call.
     *  Stop sending video. Remove video. Send re-INVITE with inactive video.
     *  Optionally can be used options.extraHeaders
     */
    dsStopSendingVideo(options = {}) {
        if (!this.hasDsEnabledSendVideo()) {
            DinstarUA.dsLog('DS: dsStopSendingVideo(). Already stopped');
            return Promise.reject('video already stopped');
        }
        DinstarUA.dsLog('DS: dsStopSendingVideo()');
        return DinstarUA.ua.webrtcapi.connection.dsRemoveVideo(this.getDsRTCPeerConnection(), this.getDsRTCLocalStream())
            .catch(e => {
                DinstarUA.dsLog('DS: stopSendingVideo(). Remove video error', e);
                throw e;
            })
            .then(() => {
                this._setDsEnabledSendVideo(false);
                this.data['_wasUsedSendVideo'] = true;
                return this._dsRenegotiate(options);
            });
    }

    dsMuteAudio(set) {
        DinstarUA.dsLog(`DS: dsMuteAudio() arg=${set} `);
        if (set) {
            this.uaRTCSession.mute({ audio: true, video: false });
        } else {
            this.uaRTCSession.unmute({ audio: true, video: false });
        }
    }

    dsMuteVideo(set) {
        DinstarUA.dsLog(`DS: dsMuteVideo() arg=${set} `);
        if (set) {
            this.uaRTCSession.mute({ audio: false, video: true });
        } else {
            this.uaRTCSession.unmute({ audio: false, video: true });
        }
    }


    /*
     * To enable/disable receive video
     * Set enabledReceiveVideo flag, and set corresponding mode for video transceiver (if exists)
     * Returns true if video transceiver exists, in the case call: reInvite({ showStreams: true })
     */
    enableDsReceiveVideo(enable) {
        this._setDsEnabledReceiveVideo(enable);
        let conn = this.getDsRTCPeerConnection();
        let vt = DinstarUA.ua.webrtcapi.connection.getDsTransceiver(conn, 'video');
        if (vt !== null) {
            let dir = this.getDsEnabledVideoState();
            DinstarUA.ua.webrtcapi.transceiver.setDsDirection(vt, dir);
        }
        DinstarUA.dsLog(`DS: enableDsReceiveVideo(${enable}) ${vt !== null ? "" : "No video transceiver"}`);
        return vt !== null;
    }

    dsSendReInvite(options = {}) {
        DinstarUA.dsLog('DS: dsSendReInvite()');
        return this._dsDoRenegotiate(options)
            .then(() => {
                if (options.showStreams) {
                    let localStream = this.getDsRTCLocalStream();
                    let remoteStream = this.getDsRTCRemoteStream();
                    // DinstarUA.dsLog('DS>>: [after send re-INVITE] callShowStreams', this, localStream, remoteStream);
                    DinstarUA.ua.listeners.callShowStreams(this, localStream, remoteStream);
                }
            });
    }

    // screen sharing.
    dsStartScreenSharing(stream, modes = { localScreenSharing: true, enabledReceiveVideo: true, separateVideo: false }) {
        DinstarUA.dsLog('DS: dsStartScreenSharing');
        if (!stream)
            return Promise.reject('missed stream argument');
        if (this.data['_screenSharing'])
            return Promise.reject('the call is already using screen-sharing');
        let enabledReceiveVideo = modes && modes.enabledReceiveVideo !== false; // undefined | true => true
        let track = stream.getVideoTracks()[0];
        let onEnded = undefined;
        if (modes.localScreenSharing) {
            onEnded = this._dsOnEndedScreenSharingTrack.bind(this);
            track.addEventListener('ended', onEnded);
        }
        this.data['_screenSharing'] = {
            stream: stream,            // screen sharing video track
            onended: onEnded,                 // callback
            hadSendVideo: this.hasDsSendVideo() // if was video before screen sharing
        };
        let wasUsedSendVideo = this.data['_wasUsedSendVideo'];
        this._setDsEnabledSendVideo(true);
        this._setDsEnabledReceiveVideo(enabledReceiveVideo);

        return DinstarUA.ua.webrtcapi.connection.addDsVideo(this.getDsRTCPeerConnection(), this.getDsRTCLocalStream(), track, this.hasDsEnabledReceiveVideo(), wasUsedSendVideo)
            .catch(e => {
                DinstarUA.dsLog('DS: dsStartScreenSharing() error', e);
                this.data['_screenSharing'] = null;
                throw e;
            })
            .then(() => {
                let options = { extraHeaders: ['X-Screen-Sharing: on'] };
                return this._dsRenegotiate(options);
            });
    }

    dsStopScreenSharing() {
        DinstarUA.dsLog('DS: dsStopScreenSharing');
        if (!this.data['_screenSharing'])
            return Promise.reject('the call does not use screen-sharing');
        return this._dsOnEndedScreenSharing('called dsStopScreenSharing()');
    }


    dsSendDTMF(tone) {
        let useWebRTC = DinstarUA.ua.dtmfUseWebRTC;
        if (useWebRTC && ['safari', 'ios_safari'].includes(DinstarUA.ua.browser)) {
            let dtmfSender = DinstarUA.ua.webrtcapi.connection.getDsDTMFSender(this.uaRTCSession.connection);
            if (dtmfSender === undefined) { // If used obsolete Safari send DTMF as SIP INFO
                useWebRTC = false;
            }
        }
        DinstarUA.dsLog(`DS: dsSendDTMF() tone=${tone} ${useWebRTC ? '[RFC2833]' : '[INFO]'}`);
        let options = {
            duration: DinstarUA.ua.dtmfDuration,
            interToneGap: DinstarUA.ua.dtmfInterToneGap,
            transportType: useWebRTC ? 'RFC2833' : 'INFO'
        };
        this.uaRTCSession.sendDTMF(tone, options);
    }

    dsSendInfo(body, contentType, extraHeaders = null) {
        DinstarUA.dsLog('DS: sendInfo()', body, contentType, extraHeaders);
        let options = (extraHeaders !== null) ? { extraHeaders: extraHeaders } : undefined;
        this.uaRTCSession.sendInfo(contentType, body, options);
    }

    /*
    * To restore call "remote hold" state after page reload.
    */
    setDsRemoteHoldState() {
        this.uaRTCSession._remoteHold = true;
    }

    /*
     * Blind or attended transfer
     */
    dsSendRefer(callTo, probeSession = null) {
        if (!DinstarUA.ua.listeners.transferorNotification)
            throw 'transferorNotification missed in phone.setListeners()';

        let dsSession = this;
        let options = {
            eventHandlers: {
                requestSucceeded() {
                    DinstarUA.dsLog('DS>>: transferorNotification progress [REFER accepted]');
                    DinstarUA.ua.listeners.transferorNotification(dsSession, 0);
                },
                requestFailed() {
                    DinstarUA.dsLog('DS>>: transferorNotification failed [REFER failed]');
                    DinstarUA.ua.listeners.transferorNotification(dsSession, -1);
                },
                trying() {
                    DinstarUA.dsLog('DS>>: transferorNotification progress [NOTIFY 1xx]');
                    DinstarUA.ua.listeners.transferorNotification(dsSession, 0);
                },
                progress() {
                    DinstarUA.dsLog('DS>>: transferorNotification progress [NOTIFY 1xx]');
                    DinstarUA.ua.listeners.transferorNotification(dsSession, 0);
                },
                accepted() {
                    DinstarUA.dsLog('DS>>: transferorNotification success [NOTIFY 2xx]');
                    DinstarUA.ua.listeners.transferorNotification(dsSession, 1);
                },
                failed() {
                    DinstarUA.dsLog('DS>>: transferorNotification failed [NOTIFY >= 300]');
                    DinstarUA.ua.listeners.transferorNotification(dsSession, -1);
                }
            }
        };

        // REFER with header ReferTo with replaces parameter
        if (probeSession !== null) {
            options.replaces = probeSession.uaRTCSession;
        }

        this.uaRTCSession.refer(callTo, options);
    }

    getDsRTCPeerConnection() {
        return this.uaRTCSession.connection;
    }

    getDsRTCLocalStream() {
        return this.uaRTCSession._localMediaStream;
    }

    getDsRTCRemoteStream() {
        return this.data['_remoteMediaStream'];
    }

    getDsReplacesHeader() {
        if (!this.uaRTCSession.isEstablished() || !this.uaRTCSession._dialog) {
            DinstarUA.dsLog('getDsReplacesHeader(): call is not established');
            return null;
        }
        let id = this.uaRTCSession._dialog.id;
        return `${id.call_id};to-tag=${id.remote_tag};from-tag=${id.local_tag}`;
    }

    getDsVideoState() {
        if (this.hasDsSendVideo() && this.hasDsReceiveVideo()) return "sendrecv";
        if (this.hasDsSendVideo()) return "sendonly";
        if (this.hasDsReceiveVideo()) return "recvonly";
        return "inactive";
    }

    isEstablished() {
        return this.uaRTCSession.isEstablished();
    }

    isTerminated() {
        return this.uaRTCSession.isEnded();
    }

    isOutgoing() {
        return this.uaRTCSession.direction === 'outgoing';
    }

    isAudioMuted() {
        return this.uaRTCSession.isMuted().audio;
    }

    isVideoMuted() {
        return this.uaRTCSession.isMuted().video;
    }

    isLocalHold() {
        return this.uaRTCSession.isOnHold().local;
    }

    isRemoteHold() {
        return this.uaRTCSession.isOnHold().remote;
    }

    isReadyToReOffer() {
        return this.uaRTCSession._isReadyToReOffer();
    }

    isScreenSharing() {
        return !!this.data['_screenSharing'];
    }

    wasAccepted() {
        return this.data['_accepted'] === true;
    }

    dsDuration() {
        let start = this.uaRTCSession.start_time;
        if (!start)
            return 0;
        let end = this.uaRTCSession.end_time;
        if (!end)
            end = new Date();
        return Math.floor((end.getTime() - start.getTime()) / 1000);
    }

    doesScreenSharingReplaceCamera() {
        let sh = this.data['_screenSharing'];
        return sh && sh.hadSendVideo;
    }

    // Call actual video state.
    // Set by initial INVITE and re-INVITEs. HOLD re-INVITEs will be ignored.
    hasDsSendVideo() {
        return this.data._video.send;
    }

    hasDsReceiveVideo() {
        return this.data._video.receive;
    }

    hasDsVideo() {
        return this.hasDsSendVideo() && this.hasDsReceiveVideo();
    }


    // Call enabled to send/receive video
    hasDsEnabledSendVideo() {
        return this.data._video.enabledSend;
    }

    hasDsEnabledReceiveVideo() {
        return this.data._video.enabledReceive;
    }

    getDsEnabledVideoState() {
        if (this.hasDsEnabledSendVideo() && this.hasDsEnabledReceiveVideo()) return "sendrecv";
        if (this.hasDsEnabledSendVideo()) return "sendonly";
        if (this.hasDsEnabledReceiveVideo()) return "recvonly";
        return "inactive";
    }


    _setDsEnabledSendVideo(enable) {
        DinstarUA.dsLog(`DS: _setDsEnabledSendVideo(${enable})`);
        this.data._video.enabledSend = enable;
    }

    _setDsEnabledReceiveVideo(enable) {
        DinstarUA.dsLog(`DS: _setDsEnabledReceiveVideo(${enable})`);
        this.data._video.enabledReceive = enable;
    }

    _setVideoState(send, receive) {
        DinstarUA.dsLog(`DS: _setVideoState(send=${send}, receive=${receive})`);
        this.data._video.send = send;
        this.data._video.receive = receive;
    }


    _dsDoRenegotiate(options) {
        if (this.uaRTCSession.isEnded()) {
            return Promise.reject('call is ended');
        }
        return new Promise(resolve => {
            if (!this.uaRTCSession.renegotiate(options, () => resolve(true))) {
                return resolve(false);
            }
        });
    }

    _dsRenegotiate(options, attemptsLeft = 30, delay = 500) {
        DinstarUA.dsLog(`DS: _dsRenegotiate() attemptsLeft=${attemptsLeft} options=${JSON.stringify(options)}`);
        return this._dsDoRenegotiate(options)
            .then(done => {
                if (done) {
                    DinstarUA.dsLog('DS: Renegotiation success');
                    return true;
                }
                if (attemptsLeft <= 1) {
                    throw 'Too many attempts';
                }
                return new Promise(resolve => setTimeout(resolve, delay))
                    .then(() => {
                        return this._dsRenegotiate(options, attemptsLeft - 1, delay);
                    });
            })
            .catch(e => {
                DinstarUA.dsLog('DS: Renegotiation failed', e);
                throw e;
            });
    }

    _dsOnEndedScreenSharingTrack() {
        return this._dsOnEndedScreenSharing('track ended');
    }

    _dsOnEndedScreenSharing(reason) {
        let screenSharing = this.data['_screenSharing'];
        this.data['_screenSharing'] = null;
        let stream = screenSharing.stream;
        let onended = screenSharing.onended;
        if (stream && onended) {
            let track = stream.getVideoTracks()[0];
            track.removeEventListener('ended', onended);
        }
        return Promise.resolve()
            .then(() => {
                if (!this.isTerminated()) { // Restore previously sending video (if was) and send re-INVITE.
                    let connection = this.getDsRTCPeerConnection();
                    let localStream = this.getDsRTCLocalStream();
                    let options = { extraHeaders: ['X-Screen-Sharing: off'] };
                    if (screenSharing.hadSendVideo) {
                        DinstarUA.dsLog('DS: screen sharing stopped - restore previously sending video track');
                        DinstarUA.ua.webrtcapi.connection.dsReplaceSenderTrack(connection, 'video', localStream);
                        return this._dsRenegotiate(options);
                    } else {
                        DinstarUA.dsLog('DS: screen sharing stopped - stop send video');
                        return this.dsStopSendingVideo(options);
                    }
                }
            })
            .then(() => {
                if (DinstarUA.ua.listeners.callScreenSharingEnded) {
                    // DinstarUA.dsLog(`DS>>: callScreenSharingEnded "${reason}"`, this, stream);
                    DinstarUA.ua.listeners.callScreenSharingEnded(this, stream);
                }
            });
    }


}

let DinstarWebRTCApi = {
    getDsUserMedia(constraints) {
        DinstarUA.dsLog(`[webrtc] getUserMedia constraints=${JSON.stringify(constraints)}`);
        return navigator.mediaDevices.getUserMedia(constraints);
    },

    hasDsDisplayMedia() {
        return navigator.mediaDevices && navigator.mediaDevices.getDisplayMedia;
    },

    getDsDisplayMedia() {
        DinstarUA.dsLog('[webrtc] getDisplayMedia');
        return navigator.mediaDevices.getDisplayMedia({ video: true });
    },

    // Check WebRTC support. Check presence of microphone and camera
    dsCheckAvailableDevices() {
        if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia)
            return Promise.reject('不支持软电话功能');
        let cam = false,
            mic = false,
            spkr = false;
        return navigator.mediaDevices.enumerateDevices()
            .then((deviceInfos) => {
                deviceInfos.forEach(function (d) {
                    switch (d.kind) {
                        case 'videoinput':
                            cam = true;
                            break;
                        case 'audioinput':
                            mic = true;
                            break;
                        case 'audiooutput':
                            spkr = true;
                            break;
                    }
                })
                if (navigator.webkitGetUserMedia === undefined) { // Not Chrome
                    spkr = true;
                }
                if (!spkr)
                    return Promise.reject('找不到扬声器！请连接一个并重新加载');
                if (!mic)
                    return Promise.reject('找不到麦克风！请连接一个并重新加载');

                return Promise.resolve(cam);
            })
    },

    transceiver:
    {
        setDsDirection(transceiver, direction) {
            let kind = '';
            if (transceiver.sender.track !== null)
                kind = transceiver.sender.track.kind;
            else if (transceiver.receiver.track !== null)
                kind = transceiver.receiver.track.kind;
            DinstarUA.dsLog(`[webrtc] set ${kind} transceiver direction=${direction}`);
            transceiver.direction = direction;
        }
    },

    stream:
    {
        // For logging
        getDsInfo(stream) {
            function getTrackInfo(tr) {
                return tr.length > 0 ? tr[0].enabled.toString() : '-';
            }

            if (stream === null)
                return Promise.resolve('stream is null');
            return Promise.resolve(`audio: ${getTrackInfo(stream.getAudioTracks())} video: ${getTrackInfo(stream.getVideoTracks())}`)
        },
    },

    connection:
    {
        addDsEventListener(connection, eventName, listener) {
            DinstarUA.dsLog(`[webrtc] Connection addDsEventListener ${eventName}`);
            if (eventName !== 'track')
                return Promise.reject(`Wrong event name: ${eventName}`);
            connection.addEventListener(eventName, listener);
            return Promise.resolve();
        },

        addDsVideo(connection, localStream, videoTrack, enabledReceiveVideo, wasUsedSendVideo) {
            DinstarUA.dsLog('[webrtc] Connection addDsVideo');
            let vt = DinstarUA.ua.webrtcapi.connection.getDsTransceiver(connection, 'video');
            if (vt !== null) {
                let dir = enabledReceiveVideo ? 'sendrecv' : 'sendonly';
                DinstarUA.ua.webrtcapi.transceiver.setDsDirection(vt, dir);
            }

            if (vt === null || (vt.sender.track === null && !wasUsedSendVideo)) {
                DinstarUA.dsLog('[webrtc] addDsVideo (connection addTrack)');
                connection.addTrack(videoTrack, localStream);
                return Promise.resolve(true);
            } else {
                DinstarUA.dsLog('[webrtc] addDsVideo (video transceiver sender replaceTrack)');
                return vt.sender.replaceTrack(videoTrack)
                    .then(() => {
                        return false;
                    });
            }
        },

        // For logging
        getDsTransceiversInfo(connection) {
            function getTransInfo(t) {
                return t === null ? 'none' : `d=${t.direction} c=${t.currentDirection}`;
            }

            let ts = connection.getTransceivers();
            let at = DinstarUA.ua.webrtcapi.connection.getDsTransceiver(connection, 'audio');
            let vt = DinstarUA.ua.webrtcapi.connection.getDsTransceiver(connection, 'video');
            return Promise.resolve(`(${ts.length}) audio ${getTransInfo(at)} video ${getTransInfo(vt)}`);
        },

        getDsTransceiver(connection, kind) {
            for (let t of connection.getTransceivers()) {
                if (t.sender !== null && t.sender.track !== null && t.sender.track.kind === kind) {
                    return t;
                }
                if (t.receiver !== null && t.receiver.track !== null && t.receiver.track.kind === kind) {
                    return t;
                }
            }
            return null;
        },

        getDsDTMFSender(connection) {
            let sender = connection.getSenders().find((s) => {
                return s.track && s.track.kind === 'audio';
            });
            if (sender && sender.dtmf)
                return sender.dtmf;
            return undefined;
        },

        dsRemoveVideo(connection, localStream) {
            DinstarUA.dsLog('[webrtc] Connection dsRemoveVideo');
            let vt = DinstarUA.ua.webrtcapi.connection.getDsTransceiver(connection, 'video');
            if (vt === null)
                return Promise.reject('no video transceiver found');
            connection.removeTrack(vt.sender);

            if (localStream) {
                for (let track of localStream.getVideoTracks()) {
                    localStream.removeTrack(track);
                    track.stop();
                }
            }
            return Promise.resolve();
        },

        dsReplaceSenderTrack(connection, kind, stream) {
            DinstarUA.dsLog(`[webrtc] dsReplaceSenderTrack ${kind}`);
            let foundSender = null;
            for (let sender of connection.getSenders()) {
                if (sender.track !== null && sender.track.kind === kind) {
                    foundSender = sender;
                    break;
                }
            }
            if (foundSender === null)
                return Promise.reject(`No ${kind} sender`);
            let tracks = (kind === 'audio') ? stream.getAudioTracks() : stream.getVideoTracks();
            if (tracks.length === 0)
                return Promise.reject(`No ${kind} track`);
            return foundSender.replaceTrack(tracks[0]);
        },

        // "types" example ['outboud-rtp', 'inbound-rtp']
        getDsStats(connection, types) {
            let str = '';
            return connection.getDsStats(null)
                .then(report => {
                    report.forEach(now => {
                        if (types.includes(now.type)) {
                            str += ' {';
                            let first = true;
                            for (let key of Object.keys(now)) {
                                if (first) first = false;
                                else str += ',';
                                str += (key + '=' + now[key]);
                            }
                            str += '} \r\n';
                        }
                    });
                    return str;
                })
        }
    }
}

class DinstarSDP {
    constructor(sdp) {
        this.start = [];
        this.media = [];
        let lines = sdp.split('\n').map(l => l.trim()).filter(l => l.length > 0);
        let current = this.start;
        for (let line of lines) {
            if (line.startsWith('m=')) {
                current = [];
                this.media.push(current);
            }
            current.push(line);
        }
    }

    getDsMediaDirection(type, remote) {
        let dir = this.getDsMediaDirectionValue(type);
        switch (dir) {
            case 'sendrecv':
                return [true, true, dir];
            case 'sendonly':
                return remote ? [false, true, dir] : [true, false, dir];
            case 'recvonly':
                return remote ? [true, false, dir] : [false, true, dir];
            case null:
            case 'inactive':
                return [false, false, dir];
        }
    }

    getDsMediaDirectionValue(type) {
        let media = this.getDsMedia(type);
        if (media === null)
            return null;

        let t;
        let result = 'sendrecv';
        for (let line of this.start) {
            if ((t = DinstarSDP.checkSendRecv(line)) !== null) {
                result = t;
                break;
            }
        }
        for (let line of media) {
            if ((t = DinstarSDP.checkSendRecv(line)) !== null) {
                result = t;
                break;
            }
        }
        return result;
    }

    getDsMedia(type) {
        for (let m of this.media)
            if (m.length > 0 && m[0].startsWith('m=' + type))
                return m;
        return null;
    }


    toString() {
        let result = this.start;
        for (let m of this.media) {
            result = result.concat(m);
        }
        return result.join('\r\n') + '\r\n';
    }


    static checkSendRecv(line) {
        switch (line) {
            case 'a=sendrecv':
                return 'sendrecv';
            case 'a=sendonly':
                return 'sendonly';
            case 'a=recvonly':
                return 'recvonly';
            case 'a=inactive':
                return 'inactive';
            default:
                return null;
        }
    }
}

