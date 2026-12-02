import { Toast } from 'antd-mobile';
import DeviceHelper from './DeviceHelper';
(function () {

    String.prototype.format = function () {
        var args = arguments;
        return this.replace(/{\d}/g, function (a) {
            return args[parseInt(a.replace(/({)|(})/g, ''))];
        });
    }
    window.sendScanResult = function sendScanResult(scanCode) {
        var activeEle = document.activeElement;
        if (activeEle) {

            activeEle.value = scanCode;
            //alert(activeEle.value);
            //activeEle.setAttribute("value",scanCode);
            //alert(activeEle.parentElement.outerHTML);
            window.fireKeyEvent(activeEle, "keypress", 13);
        } else {
            Toast.info(scanCode);
        }
    }
    window.Toast = {
        isLoading: false,
        show: function show(content, triNotice, duration, mask) {
            duration = isNaN(duration) ? 1 : duration;
            if (triNotice === true) {
                duration = 3;
                DeviceHelper.callDeviceFunc('WARNING_NOTICE', '');
            }
            return Toast.show(content, duration, mask);
        },
        info: function info(content, triNotice, duration, onClose, mask) {
            duration = isNaN(duration) ? 1 : duration;
            if (triNotice === true) {
                duration = 3;
                DeviceHelper.callDeviceFunc('WARNING_NOTICE', '');
            }
            return Toast.info(content, duration, onClose, mask);
        },
        success: function success(content, duration, onClose, mask) {
            duration = isNaN(duration) ? 1 : duration;
            return Toast.success(content, duration, onClose, mask);
        },
        fail: function fail(content, triNotice, duration, onClose, mask) {
            duration = isNaN(duration) ? 3 : duration;
            if (triNotice === true) {
                DeviceHelper.callDeviceFunc('WARNING_NOTICE', '');
            }
            return Toast.fail(content, duration, onClose, mask);
        },
        offline: function offline(content, triNotice, duration, onClose, mask) {
            duration = isNaN(duration) ? 3 : duration;
            if (triNotice === true) {
                DeviceHelper.callDeviceFunc('WARNING_NOTICE', '');
            }
            return Toast.offline(content, duration, onClose, mask);
        },
        loading: function loading(content, duration, onClose, mask) {
            window.Toast.isLoading = true;
            duration = isNaN(duration) ? 0 : duration;
            return Toast.loading(content, duration, onClose, mask);
        },
        hide: function hide() {
            Toast.hide();
            setTimeout(() => {
                window.Toast.isLoading = false;
            }, 500);
        }
    }

    window.fireKeyEvent = function (el, evtType, keyCode) {
        var doc = el.ownerDocument,
            win = doc.defaultView || doc.parentWindow,
            evtObj;
        if (doc.createEvent) {
            if (win.KeyEvent) {
                evtObj = doc.createEvent('KeyEvents');
                evtObj.initKeyEvent(evtType, true, true, win, false, false, false, false, keyCode, 0);
            }
            else {
                evtObj = doc.createEvent('UIEvents');
                Object.defineProperty(evtObj, 'keyCode', {
                    get: function () { return this.keyCodeVal; }
                });
                Object.defineProperty(evtObj, 'which', {
                    get: function () { return this.keyCodeVal; }
                });
                evtObj.initUIEvent(evtType, true, true, win, 1);
                evtObj.keyCodeVal = keyCode;
                if (evtObj.keyCode !== keyCode) {
                    console.log("keyCode " + evtObj.keyCode + " 和 (" + evtObj.which + ") 不匹配");
                }
            }
            el.dispatchEvent(evtObj);
        }
        else if (doc.createEventObject) {
            evtObj = doc.createEventObject();
            evtObj.keyCode = keyCode;
            el.fireEvent('on' + evtType, evtObj);
        }
    }

    if (typeof Object.assign !== 'function') {
        Object.prototype.assign = function (target, obj) {
            var o;
            if (typeof obj == "object") {
                if (obj === null) {
                    o = null;
                } else {
                    if (obj instanceof Array) {
                        o = [];
                        for (var i = 0, len = obj.length; i < len; i++) {
                            o.push(clone(obj[i]));
                        }
                    } else {
                        o = {};
                        for (var j in obj) {
                            o[j] = clone(obj[j]);
                        }
                    }
                }
            } else {
                o = obj;
            }
            return o;
        }
    }

    function clone(obj) {
        var o;
        if (typeof obj == "object") {
            if (obj === null) {
                o = null;
            } else {
                if (obj instanceof Array) {
                    o = [];
                    for (var i = 0, len = obj.length; i < len; i++) {
                        o.push(clone(obj[i]));
                    }
                } else {
                    o = {};
                    for (var j in obj) {
                        o[j] = clone(obj[j]);
                    }
                }
            }
        } else {
            o = obj;
        }
        return o;
    }
})();