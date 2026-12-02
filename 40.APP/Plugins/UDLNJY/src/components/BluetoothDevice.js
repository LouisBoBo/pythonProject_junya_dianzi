import { List, Button, WhiteSpace, Modal, Toast, Accordion, Radio, Switch } from 'antd-mobile';
import localStorage from '../utils/localStorage';
import DeviceHelper from '../utils/DeviceHelper';

const RadioItem = Radio.RadioItem;
const AccordionPanel = Accordion.Panel;

class BluetoothDevice extends React.Component {
    constructor(props) {
        super(props);
        const that = this;
        DeviceHelper.callDeviceFunc('GET_BTH_DEVICES', '');
        DeviceHelper.deviceCallback('BTH_DEVICES_DATA', function (obj) {
            if (Array.isArray(obj) && obj.length > 0) {
                that.setState({
                    BTH_MAC_DATAS: obj
                });
            } else {
                Toast.info("请确认蓝牙是否打开，并配对成功", 2);
            }
        });
        const bthObj = localStorage.get('BTH_ADDRESS') || {};
        const is_connect = localStorage.get("isConnectPrinter") || false;
        this.state={
            bluetoothAddress: bthObj.value||'',
            bluetoothName: bthObj.label||'',
            showBluetooth:false,
            BTH_MAC_DATAS:[{"label":"AC:3F:A4:84:64:41","value":"AC:3F:A4:84:64:41"}],
            isConnectPrinter:is_connect,
        };
    }

    connectPrinter=()=>{
        const { bluetoothAddress } = this.state;
        const that = this;
        if(typeof bluetoothAddress !== "string" || bluetoothAddress.length < 5){
            Toast.info("请选择匹配的蓝牙设备",2);
            return;
        }
        DeviceHelper.callDeviceFunc('CONNECT_BLUETOOTH', bluetoothAddress);
        DeviceHelper.deviceCallback('CHANGE_CONNECT_STATE',function(obj){
            let ic_connect =  obj === true || obj === "true";
            that.setState({
                isConnectPrinter: ic_connect
            });
            localStorage.add("isConnectPrinter", ic_connect);
        });
    }

    printTest=()=>{
        const { bluetoothAddress } = this.state;
        if(typeof bluetoothAddress !== "string" || bluetoothAddress.length < 5){
            Toast.info("请选择匹配的蓝牙设备",2);
            return;
        }
        DeviceHelper.callDeviceFunc('PRINT_TEST', '');
    }

    disconnectPrinter=()=>{
        DeviceHelper.callDeviceFunc('CLOSE_DEVICE', '');
        localStorage.remove("isConnectPrinter");
        this.setState({
            isConnectPrinter:false
        });
    }
    
    onChangeBluetoothAddr=(val)=>{
        let item = Array.isArray(val) ? val[0] : val;
        this.setState({
            bluetoothName: item.label,
            bluetoothAddress:item.value,
        });
        localStorage.add('BTH_ADDRESS', item);
    }

    toggleVisible = () => {
        const {showBluetooth} = this.state;
        this.setState({
            'showBluetooth':!showBluetooth,
        });
    }

    render() {
        const {BTH_MAC_DATAS,bluetoothName,showBluetooth} = this.state;
        const that = this;
        return (
            <Modal popup visible={showBluetooth} animationType="slide-up">
                <List style={{ backgroundColor: 'white' }}>
                    <Accordion defaultActiveKey="0">
                        <AccordionPanel header="已匹配的蓝牙设备">
                            <List>
                                {
                                    BTH_MAC_DATAS.map(function (item, idx) {
                                        return (<RadioItem key={item.value} checked={bluetoothName === item.label}
                                            onChange={() => that.onChangeBluetoothAddr(item)}> {item.label}</RadioItem>);
                                    })
                                }
                            </List>
                        </AccordionPanel>
                    </Accordion>
                    <List.Item extra={<Switch checked={this.state.isConnectPrinter} disabled />}>是否连接打印机</List.Item>
                    <List.Item style={{ textAlign: 'center' }}>
                        <Button type="ghost" size="small" inline disabled={!this.state.isConnectPrinter} onClick={this.disconnectPrinter}>断开打印机</Button>
                        <Button type="ghost" size="small" inline disabled={!this.state.isConnectPrinter} onClick={this.printTest} style={{ marginLeft: '10px' }}>打印测试</Button>
                        <Button type="primary" size="small" inline disabled={this.state.isConnectPrinter} onClick={this.connectPrinter} style={{ marginLeft: '10px' }}>连接打印机</Button>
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

export default BluetoothDevice;
