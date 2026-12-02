import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import TemplateConfiguration from '../TemplateConfiguration';
import * as Homedata from '../../../services/homedata'
import Inherit from '../Inherit';

class Home extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            user: this.UserName,
            service: '',
        }
    }

    //接收用户数据
    BackUser = (user) => {
        var data = user.split(",");
        console.log(data);
        global.constants.userName = data[0];
        //当前用户名
        this.UserName = data[0];
    };

    componentDidMount(){
        this.initUser(this)
        
    }

   

    GetDefaultHome = () => {
        // console.log(this.state.user);
        Homedata.GetDefaultHome('xxc').then(res => {
            if(res == undefined) return
            console.log(res);
            this.setState({service: res.data})
        })
    }
    render(){
        return (
            <div style={{height: '100vh'}} >
                <TemplateConfiguration id={this.state.service} />
                
            </div>
            
            
        )
    }
}

const HomeCom = createForm()(Home);

export default connect( (arg) => {
    return { ...arg };
})(HomeCom);