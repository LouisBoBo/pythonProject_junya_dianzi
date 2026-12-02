/**
 * 压缩图片base64
 * @param {*} base64String 图片base64字符串
 * @param {*} w 宽度
 * @param {*} quality 压缩质量（0-1）
 * @returns 压缩后的图片base64
 */
export function compress(base64String, w, quality) {
    var getMimeType = function (urlData) {
        var arr = urlData.split(',');
        var mime = arr[0].match(/:(.*?);/)[1];
        // return mime.replace("image/", "");
        return mime;
    };
    var newImage = new Image();
    var imgWidth, imgHeight;

    var promise = new Promise(resolve => newImage.onload = resolve);
    newImage.src = base64String;
    return promise.then(() => {
        imgWidth = newImage.width;
        imgHeight = newImage.height;
        var canvas = document.createElement("canvas");
        var ctx = canvas.getContext("2d");
        if (Math.max(imgWidth, imgHeight) > w) {
            if (imgWidth > imgHeight) {
                canvas.width = w;
                canvas.height = w * imgHeight / imgWidth;
            } else {
                canvas.height = w;
                canvas.width = w * imgWidth / imgHeight;
            }
        } else {
            canvas.width = imgWidth;
            canvas.height = imgHeight;
        }
        ctx.clearRect(0, 0, canvas.width, canvas.height);
        ctx.drawImage(newImage, 0, 0, canvas.width, canvas.height);
        var base64 = canvas.toDataURL(getMimeType(base64String), quality);
        // console.log(base64);
        return base64;
    });
}

//获取GUID
export function GetGuid() {
    var Guid = {
        NewGuid: function () {
            var guid = (this._G() + this._G() + "-" + this._G() + "-" + this._G() + "-" + this._G() + "-" + this._G() + this._G() + this._G()).toUpperCase();
            return guid;
        },
        _G: function () {
            return (((1 + Math.random()) * 0x10000) | 0).toString(16).substring(1);
        }
    };
    return Guid.NewGuid();
}

//判断当前是否是正式环境
export function isProdutionEnv() {
    return global.constants.serverip == 'http://192.168.1.81:6912/api';//这里服务器地址为项目的正式环境地址
}
/**
 * 防抖
 * @param {*} func 
 * @param {*} delay 
 * @returns 
 */
export function debounce(func, delay = 500) {
    
    let timer;
    return function (...args) {
        clearTimeout(timer);
        timer = setTimeout(() => {
        func.apply(this, args);
      }, delay);
    };
  }