const PDADeviceHelper = function () {
    let callbackFunc = {};
    document.addEventListener('message', function(e) {
        let josn = {};
        try {
            josn = JSON.parse(e.data);
        } catch (error) {
            josn = {};
        }
        let callback = callbackFunc[josn.actionType];
        if(typeof callback !== "function"){
            return;
        }
        callback(josn.datas);
    });

    return {
        callDeviceFunc: function (funcName, params) {
            try {
                if(typeof window.PDA === "object"){
                    const pdaFunc = window.PDA[funcName];
                    if(pdaFunc && typeof pdaFunc === "function"){
                        if(funcName === "printLable"){
                            PDA.printLable(params);
                        }
                        if(funcName === "printBarcode"){
                            PDA.printBarcode(JSON.stringify(params));
                        }
                    }
                }else{
                    window.postMessage(JSON.stringify({
                        'actionType': funcName,
                        'datas': params
                    }));
                }
            } catch (error) {
                //alert(error.message);
            }
        },
        deviceCallback: function (actionType, callback) {
            if (typeof callback !== "function") {
                return;
            }
            callbackFunc[actionType] = callback;
        }
    };
};
const DeviceHelper = PDADeviceHelper();
export default DeviceHelper;