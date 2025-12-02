(function () {
    if (!window.CCConfig) return;

    var ids = window.CCConfig.ids;

    let useWebRTC = true;
    let audioCtx = {
        audioContext: new (window.AudioContext || window.webkitAudioContext)(),
        gainNode: null,
        audioSource: null,
        audioSourceStream: null,
        audioDestination: null,
        gainValue: 2,
        gainTime: 13
    };

    let audioPlayer = new AudioPlayer();
    let SoundConfig = {
        generateTones: {
            // Phone ringing, busy and other tones vary in different countries.
            // Please see: https://www.itu.int/ITU-T/inr/forms/files/tones-0203.pdf

            /* Germany
             ringingTone: [{ f: 425, t: 1.0 }, { t: 4.0 }],
             busyTone: [{ f: 425, t: 0.48 }, { t: 0.48 }],
             disconnectTone: [{ f: 425, t: 0.48 }, { t: 0.48 }],
             autoAnswerTone: [{ f: 425, t: 0.3 }]
            */

            /* France
             ringingTone: [{f:400, t:1.5}, {t:3.5}],
             busyTone: [{ f: 400, t: 0.5 }, { t: 0.5 }],
             disconnectTone: [{ f: 400, t: 0.5 }, { t: 0.5 }],
             autoAnswerTone: [{ f: 400, t: 0.3 }]
            */

            /* Great Britain */
            ringingTone: [{ f: [400, 450], t: 0.4 }, { t: 0.2 }, { f: [400, 450], t: 0.4 }, { t: 2.0 }],
            busyTone: [{ f: 400, t: 0.375 }, { t: 0.375 }],
            disconnectTone: [{ f: 400, t: 0.375 }, { t: 0.375 }],
            autoAnswerTone: [{ f: 400, t: 0.3 }],

            /* keep alive unaudible sound */
            keepAliveTone: [{ f: 20000, t: 0.1 }]
        },
        downloadSounds: [
            { ring: 'ring1' }, // ring1 by default (user can select other ring)
            'jay',
            'bell'

        ],
        play: {
            outgoingCallProgress: { name: 'ringingTone', loop: true, volume: 0.2 },
            busy: { name: 'busyTone', volume: 0.2, repeat: 4 },
            disconnect: { name: 'disconnectTone', volume: 0.2, repeat: 3 },
            autoAnswer: { name: 'autoAnswerTone', volume: 0.2 },
            incomingCall: { name: 'ring', loop: true, volume: 1.0, dropDisabled: true },
            incomingMessage: { name: 'bell', volume: 1.0 },
            dtmf: { volume: 0.15 },
            mycall: { name: 'jay', volume: 1.0 },
            keepAliveBeep: { name: 'keepAliveTone', volue: 0.01 }
        },
        version: '4-Apr-2022'
    }

    // Local helper that does not conflict with jQuery's $ symbol
    function getEl(id) { return document.getElementById(id); }

    function setStatus(text) {
        var el = document.getElementById('callStatus');
        if (el) el.textContent = text;
        var sp = document.getElementById('spStatus');
        if (sp) sp.textContent = text;
        // Update colored indicator
        var dot = document.getElementById('sipIndicator');
        var btncall = document.getElementById('btnCall');
        
        if (dot) {
            dot.classList.remove('dot-ok','dot-warn','dot-error');
            if (text === 'Ready' || text === 'Registered' || text === 'Connected' || text === 'In call') dot.classList.add('dot-ok');
            else if (text === 'Ringing...' || text === 'Initializing...') dot.classList.add('dot-warn');
            else dot.classList.add('dot-error');
        }
    }

    function notifyError(message) {
        setStatus('Error');
        try {
            if (window.swal) {
                swal({ title: 'SIP Error', text: message, type: 'error', confirmButtonClass: 'btn btn-danger mt-2' });
            } else {
                alert(message);
            }
        } catch (_) {
            try { console.error(message); } catch(e) {}
        }
    }

    function validateConfig() {
        var problems = [];
        if (!sipUser || !sipUser.trim()) problems.push('User extension is missing.');
        if (!sipPass || !sipPass.trim()) problems.push('SIP password is missing.');
        if (!sipDomain || !sipDomain.trim()) problems.push('SIP server/domain is missing.');
        if (!wssUri || !wssUri.trim()) problems.push('WSS URI is missing.');

        if (problems.length) {
            // no popup, only status and indicator
            var btncall = document.getElementById('btnCall');

            setStatus('SIP not ready');
            return false;
        }
        return true;
    }

    function getVal(id) { var el = getEl(id); return el ? el.value : ''; }
    function setVal(id, val) {
        var el = getEl(id);

        if (el) {
           
            if (el instanceof HTMLSelectElement) {
                for (var i = 0; i < el.options.length; i++) {
                    if (el.options[i].text === val) {
                        el.selectedIndex = i;
                        break;
                    }
                }
            } else {
                el.value = val;
            }  
        }
    }

    var jq = window.jQuery || null;

    // SIP config from hidden fields (server-populated)
    var wssUri = getVal(ids.hdnSipWssUri);
    var sipDomain = getVal(ids.hdnSipDomain);
    var sipUser = getVal(ids.hdnSipUser);
    var sipPass = getVal(ids.hdnSipPass);

    var ua = null;
    var currentSession = null;
    var transportOk = false;
    var isRegistered = false;
    var statusTimerId = null;
    var isInCall = false;

    function ensureUA() {
        if (ua) return ua;
        // Guard: don't attempt init if config not ready
        if (!validateConfig()) {
            return null;
        }
        if (!window.JsSIP) {
            console.warn('JsSIP not loaded');
            return null;
        }
        try {
            var ws = (wssUri || '').toString().trim();
            // Accept formats: "wss://host:port", "ws://host:port", "host:port", or "[\"wss://host:port\"]"
            if (ws.startsWith('[')) {
                try { var arr = JSON.parse(ws); if (Array.isArray(arr) && arr.length) ws = arr[0]; } catch(_) {}
            }
            if (!/^wss?:\/\//i.test(ws)) {
                ws = 'wss://' + ws;
            }
            // Clean sipDomain if mistakenly includes scheme
            if (/^https?:\/\//i.test(sipDomain) || /^wss?:\/\//i.test(sipDomain)) {
                try { sipDomain = sipDomain.replace(/^\w+:\/\//i, ''); } catch(_) {}
            }
            // Final guard: user/domain must be non-empty
            if (!sipUser || !sipUser.trim() || !sipDomain || !sipDomain.trim()) {
                setStatus('SIP not ready');
                return null;
            }
            var socket = new JsSIP.WebSocketInterface(ws);
            ua = new JsSIP.UA({
                sockets: [socket],
                uri: 'sip:' + sipUser + '@' + sipDomain,
                password: sipPass,
                session_timers: false,
                register: true
            });

            ua.on('connected', function () { transportOk = true; setStatus('Connected'); updateCallAvailability(); try{ ua.register(); }catch(_){} });
            ua.on('disconnected', function () { transportOk = false; isRegistered = false; setStatus('Disconnected'); updateCallAvailability(); });
            ua.on('registered', function () { isRegistered = true; if (!isInCall) setStatus('Registered'); updateCallAvailability(); var reg = document.getElementById('sipRegState'); if (reg) reg.textContent = 'OK'; });
            ua.on('unregistered', function () { isRegistered = false; if (!isInCall) setStatus('Unregistered'); updateCallAvailability(); var reg = document.getElementById('sipRegState'); if (reg) reg.textContent = 'No'; });
            ua.on('registrationFailed', function () { isRegistered = false; if (!isInCall) setStatus('Registration failed'); updateCallAvailability(); });

            ua.start();
            return ua;
        } catch (e) {
            console.error('UA init error', e);
            // silent: reflect on indicator only
            setStatus('SIP not ready');
            return null;
        }
    }

    function updateCallAvailability() {
        // Preserve In-call status
        if (isInCall) {
            setStatus('In call');
            return;
        }
        var ready = validateConfig() && transportOk && isRegistered;
        var callBtn = document.getElementById('btnCall');
        var spCall = document.getElementById('spCall');
        if (callBtn) callBtn.disabled = !ready;
        if (spCall) spCall.disabled = !ready;
        if (!ready) {
            setStatus('SIP not ready');
        } else {
            setStatus('Ready');
        }
    }

    function waitUntilRegistered(timeoutMs) {
        return new Promise(function(resolve,reject){
            var start = Date.now();
            (function poll(){
                if (transportOk && isRegistered) return resolve(true);
                if (Date.now() - start > timeoutMs) return reject(new Error('SIP not registered'));
                setTimeout(poll, 150);
            })();
        });
    }

    function reconfigureUA(server, wss, ext, pass) {
        try {
            if (!server || !wss || !ext || !pass) return false;
            // Normalize: remove schema if user typed sip:@http
            server = server.replace(/^sip:@/i, '').replace(/^https?:\/\//i, '');
            sipDomain = server;
            wssUri = wss;
            sipUser = ext;
            sipPass = pass;

            if (ua) {
                try { ua.stop(); } catch (_) {}
                ua = null;
            }
            ensureUA();
            return true;
        } catch (e) {
            console.warn('reconfigure error', e);
            return false;
        }
    }

    function stopRemoteAudio() {
        try {
            var el = getEl('webrtc-remote-audio');
            if (el) {
                try { el.pause(); } catch(_) {}
                try { el.srcObject = null; } catch(_) {}
                try { el.removeAttribute('src'); el.load && el.load(); } catch(_) {}
            }
        } catch(_) {}
    }

    function hangupSession() {
        try {
            if (currentSession) {
                try { currentSession.terminate(); } catch(_) {}
            }
        } catch(_) {}
        currentSession = null;
    }

    function resetUA() {
        try {
            hangupSession();
            if (ua) {
                try { ua.stop(); } catch (_) {}
                ua = null;
            }
            transportOk = false;
            isRegistered = false;
            updateCallAvailability();
        } catch (_) {}
    }

    function softReset() {
        // Do not drop UA; just end session and restore readiness
        hangupSession();
        stopRemoteAudio();
        isInCall = false;
        updateCallAvailability();
    }

    var timerId = null;
    var startedAt = null;

    function startTimer() {
        stopTimer();
        startedAt = new Date();
        timerId = setInterval(function () {
            var diff = Math.floor((new Date() - startedAt) / 1000);
            var mm = ('0' + Math.floor(diff / 60)).slice(-2);
            var ss = ('0' + (diff % 60)).slice(-2);
            var el = document.getElementById('spTimer');
            if (el) el.textContent = mm + ':' + ss;
        }, 1000);
        var t = document.getElementById('spTimer');
        if (t) t.textContent = '00:00';
    }

    function stopTimer() {
        if (timerId) { clearInterval(timerId); timerId = null; }
        startedAt = null;
    }

    function startStatusMonitor() {
        if (statusTimerId) return;
        statusTimerId = setInterval(function(){
            if (!validateConfig()) return; // silent; indicator shows not ready
            ensureUA();
            try { if (ua && transportOk && !isRegistered) { ua.register(); } } catch(_) {}
            updateCallAvailability();
        }, 800); // faster checks
    }

    function call() {
        guiEnableSound();

        var number = getVal(ids.txtNumber).trim();
        var input = getEl('spDisplay');

        setVal(ids.hdndestnumber, input.value);

        if (!number) { return; }
        // Guard: prevent overlapping calls
        if (isInCall || currentSession) {
            notifyError('There is an ongoing call. Please end the current call first.');
            return;
        }

        if (!validateConfig()) { return; }

        // Ensure SIP transport and registration are ready before trying
        ensureUA();
        waitUntilRegistered(3000).then(function(){
            // Preflight mic check to surface clearer errors (e.g., mic in use/denied)
        try {
            var gum = (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) ? navigator.mediaDevices.getUserMedia({ audio: true }) : Promise.reject('Unsupported');
            gum.then(function (stream) {
                try { (stream.getTracks() || []).forEach(function(t){ t.stop(); }); } catch(_) {}

                var uaInstance = ensureUA();
                if (!uaInstance) return;

                var eventHandlers = {
                    progress: function () { setStatus('Ringing...'); },
                    failed: function (e) {
                        var cause = (e && e.cause) ? (' (' + e.cause + ')') : '';
                        setStatus('Failed'); enableButtons(true); stopTimer();
                        stopRemoteAudio();
                        notifyError('Call failed' + cause + '. Please verify SIP Settings and network connectivity.');
                        softReset();
                    },
                    ended: function () {
                        setStatus('Ended');
                        enableButtons(true);
                        stopTimer();
                        stopRemoteAudio();
                        fetchLatestCdr();
                        softReset();
                    },
                    confirmed: function () {
                        isInCall = true;
                        setStatus('In call');
                        enableButtons(false);
                        startTimer();
                        // Start duration tracking
                        setVal(ids.txtstart, formatDate(new Date()));
                        setVal(ids.txtstarttime, formatTime(new Date()));
                    }
                };

                var options = {
                    eventHandlers: eventHandlers,
                    mediaConstraints: { audio: true, video: false }
                };

                try {
                    // currentSession = uaInstance.call('sip:' + number + '@' + sipDomain, options);
                    currentSession = uaInstance.call(number, options);
                    var pc = currentSession.connection;
                    currentSession.on('addstream', function (e) {
                        // Play remote audio
                        attachAudio(e.stream);
                    });

                    // modern API
                    if (pc && pc.addEventListener) {
                        pc.addEventListener('track', function (ev) {
                            var stream2 = ev.streams && ev.streams[0];
                            if (stream2) attachAudio(stream2);
                        });
                    }
                } catch (e1) {
                    console.error('Call error', e1);
                    setStatus('Error');
                    stopRemoteAudio();
                    softReset();
                }
            }).catch(function (err) {
                var msg = 'Microphone access error.';
                try {
                    if (err && err.name === 'NotAllowedError') msg = 'Microphone permission denied by user or browser.';
                    else if (err && err.name === 'NotReadableError') msg = 'Microphone is busy or in use by another application.';
                    else if (err && err.name === 'NotFoundError') msg = 'No microphone device found.';
                } catch(_) {}
                notifyError(msg);
            });
        } catch (ex) {
            console.error(ex);
            notifyError('Unexpected error while preparing call.');
        }
        }).catch(function(){
            updateCallAvailability();
            // no popup, only indicator
            setStatus('SIP not ready');
        });
    }

    function hangup() {
        try {
            if (currentSession) {
                currentSession.terminate();
                currentSession = null;
            }
            isInCall = false;
            stopTimer();
            stopRemoteAudio();
        } catch (e) {
            console.error('Hangup error', e);
        }
    }

    function attachAudio(stream) {
        var id = 'webrtc-remote-audio';
        var el = document.getElementById(id);
        if (!el) {
            el = document.createElement('audio');
            el.id = id;
            el.autoplay = true;
            el.style.display = 'none';
            document.body.appendChild(el);
        }
        el.srcObject = stream;
    }

    function formatDate(d) {
        // dd-MMM-yyyy
        var day = ('0' + d.getDate()).slice(-2);
        var monthNames = ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'];
        var mon = monthNames[d.getMonth()];
        var yr = d.getFullYear();
        return day + '-' + mon + '-' + yr;
    }

    function formatTime(d) {
        // HH:mm:ss
        var hh = ('0' + d.getHours()).slice(-2);
        var mm = ('0' + d.getMinutes()).slice(-2);
        var ss = ('0' + d.getSeconds()).slice(-2);
        return hh + ':' + mm + ':' + ss;
    }

    function enableButtons(idle) {
        var callBtn = document.getElementById('btnCall');
        var hangBtn = document.getElementById('btnHangup');
        if (callBtn) callBtn.disabled = !idle;
        if (hangBtn) hangBtn.disabled = idle;
        if (idle) {
            // mark end time
            //var now = new Date();
            //setVal(ids.txtend, formatDate(now));
            //setVal(ids.txtendtime, formatTime(now));
            // duration in minutes
            try {
                var st = getEl(ids.txtstarttime).value;
                var en = getEl(ids.txtendtime).value;
                if (st && en) {
                    var s = st.split(':'), e = en.split(':');
                    var start = new Date(); start.setHours(+s[0], +s[1], +s[2]||0, 0);
                    var end = new Date(); end.setHours(+e[0], +e[1], +e[2]||0, 0);
                    var diff = Math.max(0, Math.round((end - start) / 60000));
                    setVal(ids.txtDuration, diff.toString());
                }
            } catch (_) {}
        }
    }

    function fetchLatestCdr() {
        // Use PageMethods static WebMethod to get latest CDR for this extension and number
        try {
            // var number = getVal(ids.txtNumber).trim();
            var number = getVal(ids.hdndestnumber).trim();
            if (!number) return;

            var url = window.CCConfig.pageUrl.replace(/\?.*$/, '') + '/GetLatestCdr';
            $.ajax({
                url: url,
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                data: JSON.stringify({ destination: number }),
                dataType: 'json'
            }).done(function (res) {
                var data = res && res.d ? res.d : null;
                // console.log(data.hangup_cause);
                if (!data) {
                    console.log('x => ' + data);
                    return;
                }

                // map values
                setVal(ids.txtstart, data.start_date);
                setVal(ids.txtstarttime, data.start_time);
                setVal(ids.txtend, data.end_date);
                setVal(ids.txtendtime, data.end_time);
                setVal(ids.txtDuration, data.duration_minutes.toString());
                setVal(ids.hdnrecordid, data.record_id);
                setVal(ids.ddlStatus, data.hangup_cause);
            }).fail(function (e) {
                console.warn('CDR fetch failed', e);
            });
        } catch (e) {
            console.warn('CDR mapping error', e);
        }
    }

    function guiEnableSound() {
        guiEnableAudioContext()
        guiEnableSound1()
    }

    function guiEnableAudioContext() {
        if (!audioCtx.audioContext || audioCtx.audioContext == null) {
            audioCtx.audioContext = new (window.AudioContext || window.webkitAudioContext)()
        } else {
            if (audioCtx.audioContext.state === 'suspended') {
                audioCtx.audioContext.resume()
            }
        }
    }

    function guiEnableSound1() {
        if (!audioPlayer.isDisabled())
            return;
        console.log('Let enable sound...');
        audioPlayer.enable()
            .then(() => {
                console.log('Sound is enabled')  
            })
            .catch((e) => {
                console.log('Cannot enable sound', e);
            });
    }

    // FIXED: Send DTMF button key - improved version for call center navigation
    function guiSendDTMF(key) {
        console.log(`DS: guiSendDTMF() attempting to send tone: ${key}`);
        
        // Check if we have an active session
        if (!currentSession) {
            console.warn('No active call session to send DTMF.');
            return;
        }

        // Play local audio feedback immediately
        try {
            audioPlayer.play(Object.assign({ 'name': key }, SoundConfig.play.dtmf));
        } catch (e) {
            console.warn('Could not play DTMF tone locally:', e);
        }

        // Send DTMF based on call state
        if (currentSession.isEstablished()) {
            // Call is established, send DTMF immediately
            sendDTMFTone(key);
        } else if (currentSession.isInProgress()) {
            // Call is in progress but not yet established, wait for confirmation
            console.log('Call in progress, waiting for establishment before sending DTMF');
            
            // Remove any existing confirmed listeners to avoid duplicates
            currentSession.removeAllListeners('confirmed');
            
            // Add one-time listener for when call gets established
            currentSession.once('confirmed', function() {
                console.log('Call confirmed, now sending DTMF tone:', key);
                sendDTMFTone(key);
            });
        } else {
            console.warn('Cannot send DTMF: call is not in progress or established');
        }
    }

    // Helper function to actually send the DTMF tone
    function sendDTMFTone(key) {
        try {
            console.log(`Sending DTMF tone: ${key} using ${useWebRTC ? 'RFC2833' : 'INFO'} method`);
            
            currentSession.sendDTMF(key, {
                duration: 160,        // Standard DTMF duration (160ms)
                interToneGap: 50,     // Gap between tones (50ms) 
                transportType: useWebRTC ? 'RFC2833' : 'INFO'
            });
            
            console.log(`DTMF tone ${key} sent successfully`);
            
        } catch (error) {
            console.error('Error sending DTMF tone:', error);
            
            // Fallback: try with INFO method if RFC2833 failed
            if (useWebRTC) {
                console.log('Retrying with INFO method...');
                try {
                    currentSession.sendDTMF(key, {
                        duration: 160,
                        interToneGap: 50,
                        transportType: 'INFO'
                    });
                    console.log(`DTMF tone ${key} sent successfully via INFO fallback`);
                } catch (fallbackError) {
                    console.error('DTMF fallback also failed:', fallbackError);
                    notifyError('Could not send DTMF tone: ' + key);
                }
            } else {
                notifyError('Could not send DTMF tone: ' + key);
            }
        }
    }

    // Bind UI events
    document.addEventListener('DOMContentLoaded', function () {
        var callBtn = document.getElementById('btnCall');
        var hangBtn = document.getElementById('btnHangup');
        if (callBtn) callBtn.addEventListener('click', function(){ $('#softphoneModal').modal('show'); });
        if (hangBtn) hangBtn.addEventListener('click', hangup);
        var spCall = document.getElementById('spCall');
        var spHang = document.getElementById('spHangup');
        var spProcess = document.getElementById('spProcess');
        var spEnd = document.getElementById('spEnd');
        if (spCall) spCall.addEventListener('click', function(){ $('#softphoneModal').modal('show'); call(); });
        if (spHang) spHang.addEventListener('click', hangup);
        if (spEnd) spEnd.addEventListener('click', function(){
            hangup();
            // fetch last cdr for this ext and current destination then close
            fetchLatestCdr();
            if (jq && jq.fn) jq('#softphoneModal').modal('hide');
        });
        // End call when modal is closed by X or backdrop
        if (jq && jq.fn) {
            jq('#softphoneModal').on('hidden.bs.modal', function(){ hangup(); fetchLatestCdr(); });
        } else {
            var modal = getEl('softphoneModal');
            if (modal) modal.addEventListener('hidden.bs.modal', function(){ hangup(); fetchLatestCdr(); });
        }
        // removed admin login from popup; UA comes from server-provided hidden fields
        // Dialpad clicks - support both jQuery and vanilla - IMPROVED FOR CALL CENTER
        if (jq && jq.fn && jq(document).on) {
            jq(document).on('click', '#softphoneModal button[data-digit]', function(){
                var d = this.getAttribute('data-digit');
                var input = getEl('spDisplay');
                if (input) { input.value = (input.value || '') + d; }
                var main = getEl(ids.txtNumber);
                if (main) { main.value = input.value; }   
                
                // Send DTMF if we're in an active call (for call center navigation)
                if (currentSession && (currentSession.isEstablished() || currentSession.isInProgress())) {
                    guiSendDTMF(d);
                } else {
                    console.log('DTMF not sent - no active call session');
                }
            });
        } else {
            var softphone = getEl('softphoneModal');
            if (softphone) {
                softphone.addEventListener('click', function(e){
                    var t = e.target;
                    if (t && t.matches && t.matches('button[data-digit]')) {
                        var d = t.getAttribute('data-digit');
                        var input = getEl('spDisplay');
                        if (input) { input.value = (input.value || '') + d; }
                        var main = getEl(ids.txtNumber);
                        if (main) { main.value = input.value; }
                        
                        // Send DTMF if we're in an active call (for call center navigation)
                        if (currentSession && (currentSession.isEstablished() || currentSession.isInProgress())) {
                            guiSendDTMF(d);
                        } else {
                            console.log('DTMF not sent - no active call session');
                        }
                    }
                });
            }
        }
        var back = getEl('spBackspace');
        if (back) back.addEventListener('click', function(){
            var input = getEl('spDisplay');
            if (!input) return;
            input.value = input.value ? input.value.slice(0, -1) : '';
            var main = getEl(ids.txtNumber);
            if (main) { main.value = input.value; }
        });
        var clearBtn = getEl('spClear');
        if (clearBtn) clearBtn.addEventListener('click', function(){
            var input = getEl('spDisplay');
            if (input) input.value = '';
            var main = getEl(ids.txtNumber);
            if (main) { main.value = ''; }
        });
        // keep display synced when field changes outside (paste/type)
        var mainInput = getEl(ids.txtNumber);
        if (mainInput) mainInput.addEventListener('input', function(){
            var disp = getEl('spDisplay');
            if (disp) disp.value = mainInput.value;
        });
        var destInput = getEl('spDisplay');
        if (destInput) destInput.addEventListener('paste', function (event) {
            var resultInput = getEl(ids.txtNumber);
            var pastedText = event.clipboardData.getData('text/plain');

            if (resultInput) resultInput.value = pastedText;
            console.log('pasted');
        });
        if (spProcess) spProcess.addEventListener('click', function(){
            // ensure CDR populated then close modal
            fetchLatestCdr();
            $('#softphoneModal').modal('hide');
        });
        // Seed display when modal opens
        if (jq && jq.fn) {
            jq('#softphoneModal').on('shown.bs.modal', function(){
                var main = getEl(ids.txtNumber);
                var disp = getEl('spDisplay');
                if (disp && main) disp.value = main.value || '';
                if (disp) disp.focus();
            });
        } else {
            var modal = getEl('softphoneModal');
            if (modal) modal.addEventListener('shown.bs.modal', function(){
                var main = getEl(ids.txtNumber);
                var disp = getEl('spDisplay');
                if (disp && main) disp.value = main.value || '';
                if (disp) disp.focus();
            });
        }
        // Keyboard support inside modal - IMPROVED FOR CALL CENTER
        var modalEl = getEl('softphoneModal');
        if (modalEl) modalEl.addEventListener('keydown', function(e){
            var disp = getEl('spDisplay');
            if (!disp) return;
            var key = e.key;
            if (/^[0-9]$/.test(key) || key === '*' || key === '#') {
                e.preventDefault();
                disp.value = (disp.value || '') + key;
                
                // Send DTMF if we're in an active call (for call center navigation)
                if (currentSession && (currentSession.isEstablished() || currentSession.isInProgress())) {
                    guiSendDTMF(key);
                } else {
                    console.log('DTMF not sent via keyboard - no active call session');
                }
            } else if (key === 'Backspace') {
                e.preventDefault();
                disp.value = disp.value ? disp.value.slice(0, -1) : '';
            } else if (key === 'Enter') {
                e.preventDefault();
                // mirror to main and call
                var main = getEl(ids.txtNumber);
                if (main) main.value = disp.value;
                call();
            }
            // mirror display to main
            var mainInput2 = getEl(ids.txtNumber);
            if (mainInput2) mainInput2.value = disp.value;
        });
        
        // Initialize SIP UA and status on page
        try {
            setStatus('Initializing...');
            ensureUA();
        } catch (_) { }

        // audioPlayer.init(ac_log);
        audioPlayer.downloadSounds('webrtc/sounds/', SoundConfig.downloadSounds)
            .then(() => {
                let tones = Object.assign({}, SoundConfig.generateTones, audioPlayer.dtmfTones);
                return audioPlayer.generateTonesSuite(tones);
            })
            .then(() => {
                console.log('audioPlayer: sounds are ready:', audioPlayer.sounds);
            });

        updateCallAvailability();
        enableButtons(true);
        startStatusMonitor();
    });
})();