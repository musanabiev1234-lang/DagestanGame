window.tropaAudio = (() => {
    let ctx = null;
    let muted = false;

    function getCtx() {
        if (muted) return null;
        if (!ctx) {
            const AudioCtx = window.AudioContext || window.webkitAudioContext;
            if (!AudioCtx) return null;
            ctx = new AudioCtx();
        }
        if (ctx.state === 'suspended') {
            ctx.resume().catch(() => {});
        }
        return ctx;
    }

    function createNoiseBuffer(audioCtx, duration) {
        const sampleRate = audioCtx.sampleRate;
        const length = Math.floor(sampleRate * duration);
        const buffer = audioCtx.createBuffer(1, length, sampleRate);
        const data = buffer.getChannelData(0);
        for (let i = 0; i < length; i++) {
            data[i] = Math.random() * 2 - 1;
        }
        return buffer;
    }

    function vibrate(pattern) {
        if (!muted && navigator.vibrate) {
            try { navigator.vibrate(pattern); } catch {}
        }
    }

    function tone(audioCtx, type, freqStart, freqEnd, startTime, duration, vol) {
        const osc = audioCtx.createOscillator();
        const gain = audioCtx.createGain();
        osc.type = type;
        osc.frequency.setValueAtTime(freqStart, startTime);
        if (freqEnd !== freqStart) {
            osc.frequency.exponentialRampToValueAtTime(Math.max(20, freqEnd), startTime + duration);
        }
        gain.gain.setValueAtTime(vol, startTime);
        gain.gain.exponentialRampToValueAtTime(0.001, startTime + duration);
        osc.connect(gain);
        gain.connect(audioCtx.destination);
        osc.start(startTime);
        osc.stop(startTime + duration);
    }

    function noise(audioCtx, filterType, freqStart, freqEnd, startTime, duration, vol) {
        const src = audioCtx.createBufferSource();
        src.buffer = createNoiseBuffer(audioCtx, duration);
        const filter = audioCtx.createBiquadFilter();
        filter.type = filterType;
        filter.frequency.setValueAtTime(freqStart, startTime);
        if (freqEnd !== freqStart) {
            filter.frequency.exponentialRampToValueAtTime(Math.max(40, freqEnd), startTime + duration);
        }
        const gain = audioCtx.createGain();
        gain.gain.setValueAtTime(vol, startTime);
        gain.gain.exponentialRampToValueAtTime(0.001, startTime + duration);

        src.connect(filter);
        filter.connect(gain);
        gain.connect(audioCtx.destination);
        src.start(startTime);
        src.stop(startTime + duration);
    }

    const sounds = {
        click(c, t) {
            tone(c, 'triangle', 420, 260, t, 0.045, 0.07);
        },
        slash(c, t) {
            noise(c, 'bandpass', 2400, 650, t, 0.14, 0.22);
            tone(c, 'sawtooth', 880, 220, t, 0.09, 0.09);
            vibrate(22);
        },
        crit(c, t) {
            noise(c, 'highpass', 3200, 900, t, 0.18, 0.28);
            tone(c, 'triangle', 1200, 1800, t, 0.08, 0.14);
            tone(c, 'sine', 160, 48, t, 0.22, 0.26);
            vibrate([30, 25, 45]);
        },
        slam(c, t) {
            tone(c, 'sine', 145, 36, t, 0.28, 0.32);
            noise(c, 'lowpass', 700, 120, t, 0.22, 0.28);
            vibrate([45, 20, 30]);
        },
        block(c, t) {
            tone(c, 'triangle', 520, 310, t, 0.12, 0.18);
            tone(c, 'sine', 960, 640, t, 0.10, 0.10);
            noise(c, 'bandpass', 1400, 900, t, 0.07, 0.12);
            vibrate(18);
        },
        playerHit(c, t) {
            tone(c, 'sawtooth', 130, 42, t, 0.24, 0.24);
            noise(c, 'lowpass', 500, 90, t, 0.18, 0.24);
            vibrate(55);
        },
        heal(c, t) {
            const notes = [293.66, 349.23, 440.0, 587.33]; // D4-F4-A4-D5
            notes.forEach((n, i) => {
                tone(c, 'sine', n, n * 1.01, t + i * 0.065, 0.22, 0.12);
            });
        },
        buff(c, t) {
            tone(c, 'triangle', 330, 660, t, 0.16, 0.14);
            tone(c, 'sine', 495, 990, t + 0.05, 0.18, 0.10);
        },
        coin(c, t) {
            tone(c, 'sine', 987.77, 987.77, t, 0.08, 0.13);
            tone(c, 'sine', 1318.51, 1318.51, t + 0.07, 0.20, 0.13);
        },
        victory(c, t) {
            const notes = [293.66, 440.0, 587.33, 739.99];
            notes.forEach((n, i) => {
                tone(c, 'triangle', n, n, t + i * 0.09, 0.35, 0.15);
            });
            vibrate([25, 40, 25, 40, 60]);
        },
        gameover(c, t) {
            const notes = [293.66, 261.63, 220.0, 174.61];
            notes.forEach((n, i) => {
                tone(c, 'sawtooth', n, n * 0.96, t + i * 0.14, 0.32, 0.09);
            });
        }
    };

    return {
        play(name) {
            const c = getCtx();
            if (!c) return;
            const fn = sounds[name];
            if (fn) fn(c, c.currentTime);
        },
        toggleMute() {
            muted = !muted;
            return muted;
        }
    };
})();
