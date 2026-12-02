 const Images = {
    getIcon:function(key, size){
        return require('./icon/'+key);
    },
    getIconBase64:function(CID)
    {
        let obj=global.constants.ImageData.filter(function(i){
        return i.CID==CID; // 过滤符合要求的item数组
        });
        return obj.length>0?obj[0].Data:require('./icon/bom.svg');
    },
    getImage:function(key, size){
        const imgObj = {
            defaultImg : require('./img/20180917211340.png'),
            LoginBackImg : require('./img/login_background.jpg'),
            testImg : require('./img/method-draw-image.svg'),
            loginUser:require('./img/login_user.svg'),
            loginPwd:require('./img/login_pwd.svg'),
            loginClear:require('./img/login_clear.svg'),
            zhihao:require('./img/wz_logo.png'),
            zh_logo:require('./img/zh_logo.jpg'),
        }
        return imgObj[key] || imgObj['defaultImg'];
    }
}
export default Images;