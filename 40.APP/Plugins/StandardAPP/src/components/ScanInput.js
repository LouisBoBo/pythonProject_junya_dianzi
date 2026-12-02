import React from 'react';
import { Input, Button, Modal } from 'antd';
import ReactDOM from 'react-dom'
window.UpLoadBarCodeText = function (barcode) {//加载RN传过来的扫描数据
    if (window.callback != undefined) {
        if (isgoback == 0)
            window.callback.UpLoadBarCodeText(barcode);
    }
};
class ScanInput extends React.Component {
    static show = params => {
        let container = document.createElement("div");
        document.body.appendChild(container);

        function closeHandle() {
            ReactDOM.unmountComponentAtNode(container);
            document.body.removeChild(container);
            container = null;
        }

        ReactDOM.render(<Scan {...params} />, container);
    };
    constructor(props) {
        super(props);
        this.state = { text: '' };
    }
     //扫描二维码，通过APP壳调用摄像头
	onscan=()=>{
		let obj = {
            "type": "scanbarcode"
        };
        let platform = navigator.platform.toString().toLowerCase();
        if (platform.indexOf('linux') >= 0) {
            //安卓设备
            window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
        }else if (platform.indexOf('iphone') >= 0) {
            //iOS设备
            window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
        }else {
            Toast.info('该操作系统下暂时不支持扫描二维码的功能！', 1);
        }
    }
    //获取二维码返回的信息
    UpLoadBarCodeText = (barcode) => {
        //判断点击的是哪一个扫描按钮，如果是1号按钮，就把返回的值给value1
        this.props.value(barcode)

    }
    //输入框内容改变事件
    onChange = (e) => {
        console.log("进入onchange")
        console.log(e.target.value)
        this.setState({
            value: e.target.value
        })

    }
    //输入框点击回车事件
    onPressEnter = (e) => {
        console.log("进入onPressEnter")
        console.log(e.target.value)
        // this.setState({
        //     value: e.target.value
        // })
        this.props.onPressEnter(e.target.value)
    }
    render() {
        const { placeholder,value, name } = this.props;
        return (
            <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', padding: '6px 0px' }}>
                {name}&nbsp;&nbsp;
                <Input
                    id='int1'
                    value={value}
                    style={{ width: '67%' }}
                    placeholder={placeholder}
                    allowClear
                    onChange={(e) => this.onChange(e)}
                    onPressEnter={(e) => this.onPressEnter(e)}
                    addonAfter={<img style={{ height: '30px' }} src={require("../assets/img/scan.png")} onClick={() => this.onscan('1')} />}
                />
            </div>

        )

    }
}
export default ScanInput