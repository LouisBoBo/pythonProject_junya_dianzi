import { List, Button, WhiteSpace, Modal, Toast, Accordion, Radio, Switch, InputItem } from 'antd-mobile';
import localStorage from '../utils/localStorage';
import DeviceHelper from '../utils/DeviceHelper';
import * as printServer from '../services/PrintService';
import '../utils/utility';

const RadioItem = Radio.RadioItem;
const AccordionPanel = Accordion.Panel;
const loadingText = '请稍候...';
const loadFailText = '请求失败...';

class PrintServerSetting extends React.Component {
    constructor(props) {
        super(props);
        const that = this;
        const { getState } = window.g_app._store;
        const user = getState().user.curUser;
        const printer = localStorage.get('printServerURL');
        const enablePrint = localStorage.get('enablePDAPrint');
        let gid = this.guid();
        this.state={
            printServerURL: printer || '',
            showPrintSet:false,
            enablePDAPrint:enablePrint,
            pdaName:user.CDISPLAY_NAME,
            deviceId:gid,
        };
    }
    
    guid =() => {
        return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function(c) {
            var r = Math.random()*16|0, v = c == 'x' ? r : (r&0x3|0x8);
            return v.toString(16);
        });
    }

    onBarcodeEnter=(e)=>{
        e.preventDefault(); // 修复 Android 上点击穿透
        if(e.key === "Enter" || e.charCode === 13){
            const { printServerURL } = this.state;
            if(!printServerURL || printServerURL.length < 10){
                Toast.info("打印服务地址有误", true);
                return;
            }
            localStorage.add('printServerURL', printServerURL);
            this.setState({showPrintSet:false});
            this.connectTest();
        }
    }

    connectTest=()=>{
        const { printServerURL,pdaName,deviceId } = this.state;
        if(!printServerURL){
            Toast.info("打印服务不能为空", true);
            return;
        }
        if(Toast.isLoading){
            return;
        }
        Toast.loading(loadingText,0);
        let url = printServerURL;
        if(printServerURL.indexOf(',') > -1){
            url = printServerURL.split(',')[0];
        }
        printServer.connectTest(url, deviceId, pdaName)
        .then(function(result){
            if(result.msg){
                Toast.info(result.msg);
            }else{
                Toast.info("连接成功");
            }
        }).catch(function () {
            Toast.hide();
            Toast.fail(loadFailText);
        });
    }

    printPackageASN = (pkgCode) => {
        const { printServerURL,deviceId,enablePDAPrint } = this.state;
        if(!enablePDAPrint){
            return;
        }
        if(Toast.isLoading){
            return;
        }
        Toast.loading(loadingText,0);
        let url = printServerURL;
        if(printServerURL.indexOf(',') > -1){
            url = printServerURL.split(',')[0];
        }
        printServer.printPackageASN(url, deviceId, pkgCode)
        .then(function(result){
            if(result.msg){
                Toast.info(result.msg);
            }else{
                Toast.info("打印成功");
            }
        }).catch(function () {
            Toast.hide();
            Toast.fail(loadFailText);
        });
    }

    setEnablePDAPrint = (enable) => {
        this.setState({enablePDAPrint:enable});
        localStorage.add('enablePDAPrint', enable);
    }

    toggleVisible = () => {
        const {showPrintSet} = this.state;
        this.setState({
            showPrintSet:!showPrintSet,
        });
    }

    render() {
        const {showPrintSet} = this.state;
        return (
            <Modal popup visible={showPrintSet} animationType="slide-up">
                <List style={{ backgroundColor: 'white' }}>
                    <InputItem placeholder="扫描服务条码" clear onKeyPress={this.onBarcodeEnter} 
                        onChange={value=>this.setState({printServerURL:value.trim()})} >扫描服务条码</InputItem>
                    <List.Item extra={<Switch checked={this.state.enablePDAPrint} onClick={(checked) => this.setEnablePDAPrint(checked)}/>}>启用PDA打印</List.Item>
                    <List.Item style={{ textAlign: 'center' }}>
                        <Button type="ghost" size="small" inline onClick={this.connectTest} style={{ marginLeft: '10px' }}>测试连接</Button>
                    </List.Item>
                    <WhiteSpace />
                    <List.Item>
                        <Button type="primary" onClick={this.toggleVisible}>返回</Button>
                    </List.Item>
                </List>
            </Modal>
        );
    }
}

export default PrintServerSetting;
