import * as React from 'react';
import { Button } from 'antd';
import Inherit from './App/Inherit';
export default class Hello extends Inherit {
    constructor(props) {
        super(props);
    }
    render() {
        return (
            <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center' }
            }>
              深圳市前海中软信息技术有限公司 
            </div >
        );
    }


}

// import React from 'react';
// import { connect } from 'dva';
// import { createForm } from 'rc-form';
// import Inherit from '../Inherit';

// class EquipCheck extends Inherit {

//     constructor(props) {
//         super(props)

//         this.state = {

//         }
//     }

//     componentDidMount() {
//         this.initUser(this)
//     }

//     render() {
//         return (
//             <div>

//             </div>
//         )
//     }
// }

// const EquipCheckCom = createForm()(EquipCheck);

// export default connect( (arg) => {
//     return { ...arg };
// })(EquipCheckCom);