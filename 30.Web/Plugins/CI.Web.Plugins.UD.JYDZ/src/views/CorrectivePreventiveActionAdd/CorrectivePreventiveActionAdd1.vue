<template>
    <div class="CorrectivePreventiveActionAdd1">
        <div class="page-header">
            <div class="title">纠正及预防措施报告</div>
            <div class="sub-header">
                <span>编号：{{ formData.CFORM_NO || 'CAR-20250101-0001' }}</span>
                <span class="ml-20">发文日期：{{ formData.CAPPLICANT_TIME }}</span>
            </div>
        </div>

        <div class="page-content">
            <el-form :model="formData" label-width="80px" size="mini" class="form-container">
                <!-- 第一行 -->
                <el-row :gutter="20">
                    <el-col :span="4">
                        <el-form-item label="发出部门：">
                            <el-select v-model="formData.CSEND_DEPT" clearable placeholder="请选择发出部门">
                                <el-option label="品质部" value="品质部"></el-option>
                                <el-option label="电测" value="电测"></el-option>
                                <el-option label="FQC" value="FQC"></el-option>
                                <el-option label="内层AOI" value="内层AOI"></el-option>
                                <el-option label="外层AOI" value="外层AOI"></el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="接受部门：">
                            <el-select v-model="formData.CRECEIVE_DEPT" placeholder="请选择接受部门" style="width: 100%"
                                @change="handleDeptChange" filterable :filter-method="filterDept">
                                <el-option v-for="item in filteredDeptList" :key="item.corg_id" :label="item.corg_name"
                                    :value="item.corg_name">
                                </el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="接受人：">
                            <el-select v-model="formData.CRECEIVE_PERSON" placeholder="请选择接受人" style="width: 100%"
                                @change="handleUserChange" filterable :filter-method="filterUser">
                                <el-option v-for="item in filteredUserList" :key="item.CID" :label="item.CDISPLAY_NAME"
                                    :value="item.CDISPLAY_NAME">
                                </el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="发出原因：">
                            <el-input v-model="formData.CSEND_REASON" placeholder="请输入发出原因"></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="风险数量：">
                            <el-input v-model="formData.NRISK_QTY" type="number" placeholder="请输入风险数量"></el-input>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第二行 -->
                <el-row :gutter="20">
                    <el-col :span="4">
                        <el-form-item label="检查数：">
                            <el-input v-model="formData.NCHECK_QTY" type="number" placeholder="请输入检查数"></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="不良数：">
                            <el-input v-model="formData.NDEFECT_QTY" type="number" placeholder="请输入不良数">
                                <template #append>
                                    <el-select v-model="formData.CDEFECT_UNIT" style="width: 60px">
                                        <el-option label="PNL" value="PNL"></el-option>
                                        <el-option label="PCS" value="PCS"></el-option>
                                        <el-option label="SET" value="SET"></el-option>
                                    </el-select>
                                </template>
                            </el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="不良率：">
                            <el-input v-model="formData.NDEFECT_RATE" type="number" placeholder="请输入不良率">
                                <template #append>%</template>
                            </el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="D/C：">
                            <el-input v-model="formData.CDC" placeholder="请输入D/C">/</el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="缺陷级别：">
                            <el-select v-model="formData.CTIME_LEVEL" placeholder="请选择缺陷级别" style="width: 100%"
                                filterable :filter-method="filterDefectLevel">
                                <el-option v-for="item in filteredDefectLevelList" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第三行 -->
                <el-row :gutter="20">
                    <el-col :span="4">
                        <el-form-item label="发生日期：">
                            <el-date-picker v-model="formData.COCCUR_DATE" type="date" style="width: 100%"
                                placeholder="      请选择发生日期"></el-date-picker>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="发生次数：">
                            <el-select v-model="formData.COCCUR_TIMES" placeholder="请选择发生次数" style="width: 100%">
                                <el-option label="初次发生" value="初次发生"></el-option>
                                <el-option label="再次发生" value="再次发生"></el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="回复时效：">
                            <el-input v-model="formData.NRESPONSE_TIME" type="number" placeholder="请输入回复时效">
                                <template #append>小时</template>
                            </el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="6">
                        <el-form-item label="责任工序：">
                            <el-select v-model="formData.CRESP_PROCESS_ID" placeholder="请选择责任工序" filterable style="width: 100%">
                                <el-option v-for="item in processList" :key="item.cid" :label="item.cprocess_name" :value="item.cid">
                                </el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第四行 -->
                <el-row :gutter="20">
                    <el-col style="margin-bottom: 2px; margin-right: 4px" :span="24">
                        <el-form-item label="发生地点：">
                            <el-checkbox-group v-model="formData.COCCUR_PLACE">
                                <el-checkbox label="来料检验">来料检验</el-checkbox>
                                <el-checkbox label="第三方转板">第三方转板</el-checkbox>
                                <el-checkbox label="生产过程">生产过程</el-checkbox>
                                <el-checkbox label="目检">目检</el-checkbox>
                                <el-checkbox label="客户投诉">客户投诉</el-checkbox>
                                <el-checkbox label="其他">其他</el-checkbox>
                                <el-checkbox label="退货">退货</el-checkbox>
                            </el-checkbox-group>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第五行开始的主要内容区域 -->
                <el-row :gutter="20">
                    <!-- 左侧主要内容 -->
                    <el-col :span="18">
                        <!-- 不良现象描述 -->
                        <el-form-item label="不良现象描述：" label-width="110px">
                            <el-input type="textarea" v-model="formData.CDEFECT_DESC" :rows="4"
                                placeholder="请输入不良现象描述"></el-input>
                        </el-form-item>

                        <!-- 图片上传 -->
                        <el-form-item label="图片上传：" label-width="110px">
                            <div class="upload-container">
                                <div class="attach-list" v-if="AttachList.length">
                                    <el-tag v-for="item in AttachList" @close="close1(item)" :key="item.name" closable
                                        effect="plain" class="attach-tag">
                                        <span @click="edit(item)">{{
                                            item.name
                                            }}</span>
                                    </el-tag>
                                </div>
                                <el-upload action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="fileList" :on-change="handleFileChange"
                                    :before-remove="handleFileRemove">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                        </el-form-item>
                        <!--移动负责部门、主导、成员到临时对策前 -->
                        <!-- <el-row :gutter="20">
                            <el-col :span="8">
                                <el-form-item
                                    label="负责部门："
                                    label-width="110px"
                                >
                                    <el-input
                                        v-model="formData.CRESP_DEPT"
                                        placeholder="请输入负责部门"
                                    ></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item
                                    label="主导："
                                    label-width="110px"
                                >
                                    <el-input
                                        v-model="formData.CLEAD"
                                        placeholder="请输入主导"
                                    ></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item
                                    label="成员："
                                    label-width="110px"
                                >
                                    <el-input
                                        v-model="formData.CMEMBERS"
                                        placeholder="请输入成员"
                                    ></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row> -->
                        <!-- 临时对策 -->
                        <!-- <el-form-item label="临时对策：" label-width="110px">
                            <el-input
                                type="textarea"
                                v-model="formData.CTEMP_ACTION"
                                :rows="4"
                                placeholder="请输入临时对策"
                            ></el-input> -->
                        <!-- 添加临时对策的附件上传 -->
                        <!-- <div class="upload-container mt-10">
                                <div
                                    class="attach-list"
                                    v-if="tempActionAttachList.length"
                                >
                                    <el-tag
                                        v-for="item in tempActionAttachList"
                                        @close="closeTempAction(item)"
                                        :key="item.name"
                                        closable
                                        effect="plain"
                                        class="attach-tag"
                                    >
                                        <span @click="edit(item)">{{
                                            item.name
                                        }}</span>
                                    </el-tag>
                                </div>
                                <el-upload
                                    action="#"
                                    list-type="picture-card"
                                    :auto-upload="false"
                                    :file-list="tempActionFileList"
                                    :on-change="handleTempActionFileChange"
                                    :before-remove="handleTempActionFileRemove"
                                >
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                        </el-form-item>  -->

                        <!-- 申请人 -->
                        <el-form-item label="申请人：" label-width="110px">
                            <div class="applicant-info">
                                <span>{{ userInfo.CDISPLAY_NAME }}</span>&nbsp;&nbsp;&nbsp;&nbsp;
                                <span class="ml-20">{{
                                    formData.CAPPLICANT_TIME
                                    }}</span>
                            </div>
                        </el-form-item>
                    </el-col>

                    <!-- 右侧备注 -->
                    <el-col :span="6">
                        <div class="remarks-section">
                            <div class="remarks-title">备注：</div>
                            <div class="remarks-content">
                                <p>供应商改善对策需在2个工作日内完成。</p>
                                <p>
                                    客户投诉需要按照客户时间要求及时回复对策。
                                </p>
                                <p>
                                    Note:The supplier corrective actions should
                                    be replied within 2 working days by
                                    supplier. The customer complain
                                    countermeasures should be replied on time
                                    according to customer requirement
                                </p>
                            </div>
                        </div>
                    </el-col>
                </el-row>
            </el-form>
        </div>
    </div>
</template>

<script>
import {
    AddDefectiveData,
    UpdateDefectiveData,
    UploadAttaches,
    GetCitemIdItems,
    GetWorkOrderList,
    GetProcessList,
    GetAllOrganization,
    GetUsersByOrg,
    GetReceiveDeptList
} from './Api'
import moment from 'moment'

export default {
    name: 'CorrectivePreventiveActionAdd1',
    props: {
        data: {
            type: Object,
            default: () => ({})
        },
        data1: {
            type: Object,
            default: () => ({})
        },
        show: {
            type: String,
            default: ''
        },
        permissionsList: {
            type: Array,
            default: () => []
        }
    },
    data() {
        return {
            loading: false,
            fileList: [],
            AttachList: [],
            tempActionFileList: [], // 临时对策的文件列表
            tempActionAttachList: [], // 临时对策的附件列表
            deptList: [], // 部门列表
            userList: [], // 用户列表
            userInfo: JSON.parse(localStorage.getItem('userInfo') || '{}'),
            selectedDeptInfo: null, // 保存选中的部门信息
            selectedUserInfo: null, // 保存选中的用户信息
            formData: {
                CFORM_NO: '',
                CSEND_DEPT: '',
                CRECEIVE_DEPT: '',
                CRECEIVE_PERSON: '',
                CSEND_REASON: '',
                NRISK_QTY: '',
                CUNIT: '',
                NCHECK_QTY: '',
                NDEFECT_QTY: '',
                CDEFECT_UNIT: 'PNL',
                NDEFECT_RATE: '',
                CDC: '/',
                CTIME_LEVEL: '',
                COCCUR_DATE: '',
                COCCUR_TIMES: '',
                NRESPONSE_TIME: '',
                CRESP_PROCESS_ID: '', // 责任工序ID
                CRESP_DEPT: '',
                CLEAD: '',
                CMEMBERS: '',
                COCCUR_PLACE: [], // 改为单选的发生地点
                CDEFECT_DESC: '',
                CAPPLICANT_TIME: moment().format('YYYY-MM-DD HH:mm:ss')
            },
            processList: [], // 责任工序列表
            filteredDeptList: [],
            filteredUserList: [],
            defectLevelList: [
                { value: '一般', label: '一般' },
                { value: '严重', label: '严重' },
                { value: '致命', label: '致命' }
            ],
            filteredDefectLevelList: []
        }
    },
    created() {
        this.init()
        this.initFilteredLists()
    },
    mounted() {
        // 组件挂载后的其他初始化操作
    },
    methods: {
        // 获取部门列表
        async getDeptList() {
            try {
                const res = await GetReceiveDeptList()
                if (res.code === 200) {
                    this.deptList = res.data.Datas || []
                    this.filteredDeptList = this.deptList
                }
            } catch (error) {
                console.error('获取部门列表失败:', error)
            }
        },

        // 获取用户列表
        async getUserList(orgId) {
            if (!orgId) return
            try {
                const res = await GetUsersByOrg({
                    org: orgId,
                    condition: '',
                    start: 1,
                    length: 2000
                })
                if (res.code === 200) {
                    this.userList = res.data.Datas || []
                    this.filteredUserList = this.userList // 初始化过滤后的用户列表
                }
            } catch (error) {
                console.error('获取用户列表失败:', error)
            }
        },

        // 部门改变时触发
        handleDeptChange(value) {
            this.formData.CRECEIVE_PERSON = '' // 清空已选择的用户
            this.userList = [] // 清空用户列表
            this.filteredUserList = [] // 清空过滤后的用户列表
            const selectedDept = this.deptList.find(
                (item) => item.corg_name === value
            )
            if (selectedDept) {
                this.selectedDeptInfo = selectedDept // 保存选中的部门信息
                this.getUserList(selectedDept.corg_id)
            }
        },

        // 用户改变时触发
        handleUserChange(value) {
            const selectedUser = this.userList.find(
                (item) => item.CDISPLAY_NAME === value
            )
            if (selectedUser) {
                this.selectedUserInfo = selectedUser // 保存选中的用户信息
            }
        },

        // 组件初始化数据
        async init() {
            // 获取部门列表
            await this.getDeptList()

            // 初始化申请人信息
            const userInfo = localStorage.getItem('userInfo')
                ? JSON.parse(localStorage.getItem('userInfo'))
                : {}
            this.formData.CAPPLICANT_TIME = moment().format(
                'YYYY-MM-DD HH:mm:ss'
            )

            // 获取责任工序列表
            await this.getProcessList()

            // 如果有传入的数据，则合并数据
            if (this.data && Object.keys(this.data).length > 0) {
                this.formData = { ...this.formData, ...this.data }
                // 如果有接收部门，则获取对应的用户列表
                if (this.formData.CRECEIVE_DEPT) {
                    const selectedDept = this.deptList.find(
                        (item) => item.corg_name === this.formData.CRECEIVE_DEPT
                    )
                    if (selectedDept) {
                        await this.getUserList(selectedDept.corg_id)
                    }
                }
            }

            // 初始化附件列表
            if (this.data1?.AttachList?.length) {
                const attachList = this.data1.AttachList.map((item) => ({
                    ...item,
                    name: item.CPATH.split('/').pop()
                }))

                // 根据CKIND分类附件
                this.AttachList = attachList.filter(
                    (item) => item.CKIND === '01'
                ) // 不良现象描述的附件
                this.tempActionAttachList = attachList.filter(
                    (item) => item.CKIND === '02'
                ) // 临时对策的附件
            }

            // 初始化临时对策的附件列表
            if (this.data1?.tempActionAttachList?.length) {
                // 临时对策的附件（CKIND = "02"）
                this.tempActionAttachList = this.data1.tempActionAttachList.map(
                    (item) => ({
                        ...item,
                        name: item.CPATH.split('/').pop()
                    })
                )
            }
        },

        // 文件改变时的处理方法
        handleFileChange(file) {
            this.fileList.push(file)
        },

        // 移除文件前的处理方法
        handleFileRemove(file) {
            const index = this.fileList.findIndex(
                (item) => item.uid === file.uid
            )
            if (index !== -1) {
                this.fileList.splice(index, 1)
            }
            return true
        },

        // 处理附件点击事件
        edit(file) {
            window.open(window.location.origin + '/' + file.CPATH)
        },

        // 删除已上传的附件
        close1(row) {
            this.AttachList.forEach((item, index) => {
                if (item.name == row.name) {
                    this.AttachList.splice(index, 1)
                    index--
                }
            })
        },

        // 临时对策文件改变时的处理方法
        handleTempActionFileChange(file) {
            this.tempActionFileList.push(file)
        },

        // 移除临时对策文件前的处理方法
        handleTempActionFileRemove(file) {
            const index = this.tempActionFileList.findIndex(
                (item) => item.uid === file.uid
            )
            if (index !== -1) {
                this.tempActionFileList.splice(index, 1)
            }
            return true
        },

        // 删除已上传的临时对策附件
        closeTempAction(row) {
            this.tempActionAttachList.forEach((item, index) => {
                if (item.name == row.name) {
                    this.tempActionAttachList.splice(index, 1)
                    index--
                }
            })
        },

        // 处理文件上传
        async handleUploadFiles() {
            const uploadPromises = [
                // 处理不良现象描述附件
                ...this.fileList.map(async (item) => {
                    if (!item.CPATH) {
                        const param = new FormData()
                        param.append('formFile', item.raw)
                        const res = await UploadAttaches(param)
                        if (res.code === 200 && res.data.Success) {
                            this.AttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: '01',
                                name: item.name
                            })
                        } else {
                            throw new Error(res.data.Content || '上传失败')
                        }
                    }
                }),
                // 处理临时对策附件
                ...this.tempActionFileList.map(async (item) => {
                    if (!item.CPATH) {
                        const param = new FormData()
                        param.append('formFile', item.raw)
                        const res = await UploadAttaches(param)
                        if (res.code === 200 && res.data.Success) {
                            this.tempActionAttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: '02',
                                name: item.name
                            })
                        } else {
                            throw new Error(res.data.Content || '上传失败')
                        }
                    }
                })
            ].filter(Boolean)

            if (uploadPromises.length) {
                await Promise.all(uploadPromises)
            }
        },

        // 修改提交方法
        async onSubmit(Mode) {
            if (this.loading) return

            try {
                // 数据验证
                if (!this.formData.CSEND_DEPT) {
                    throw new Error('请输入发出部门')
                }
                if (!this.formData.CRECEIVE_DEPT) {
                    throw new Error('请选择接受部门')
                }
                if (!this.formData.CRECEIVE_PERSON) {
                    throw new Error('请选择接受人')
                }
                if (!this.formData.CSEND_REASON) {
                    throw new Error('请输入发出原因')
                }
                if (!this.formData.NRISK_QTY) {
                    throw new Error('请输入风险数量')
                }
                if (!this.formData.NCHECK_QTY) {
                    throw new Error('请输入检查数')
                }
                if (!this.formData.NDEFECT_QTY) {
                    throw new Error('请输入不良数')
                }
                if (!this.formData.NDEFECT_RATE) {
                    throw new Error('请输入不良率')
                }
                if (!this.formData.CDC) {
                    throw new Error('请输入D/C')
                }
                if (!this.formData.CTIME_LEVEL) {
                    throw new Error('请选择缺陷级别')
                }
                if (!this.formData.COCCUR_DATE) {
                    throw new Error('请选择发生日期')
                }
                if (!this.formData.COCCUR_TIMES) {
                    throw new Error('请选择发生次数')
                }
                if (!this.formData.NRESPONSE_TIME) {
                    throw new Error('请输入回复时效')
                }
                if (!this.formData.CRESP_PROCESS_ID) {
                    throw new Error('请选择责任工序')
                }
                if (!this.formData.COCCUR_PLACE) {
                    throw new Error('请选择发生地点')
                }
                if (!this.formData.CDEFECT_DESC) {
                    throw new Error('请输入不良现象描述')
                }
                // if (!this.formData.CRESP_DEPT) {
                //     throw new Error('请输入负责部门')
                // }
                // if (!this.formData.CLEAD) {
                //     throw new Error('请输入主导')
                // }
                // if (!this.formData.CMEMBERS) {
                //     throw new Error('请输入成员')
                // }
                // if (!this.formData.CTEMP_ACTION) {
                //     throw new Error('请输入临时对策')
                // }

                // 数据格式验证
                if (
                    isNaN(Number(this.formData.NRISK_QTY)) ||
                    Number(this.formData.NRISK_QTY) < 0
                ) {
                    throw new Error('风险数量必须是大于等于0的数字')
                }
                if (
                    isNaN(Number(this.formData.NCHECK_QTY)) ||
                    Number(this.formData.NCHECK_QTY) < 0
                ) {
                    throw new Error('检查数必须是大于等于0的数字')
                }
                if (
                    isNaN(Number(this.formData.NDEFECT_QTY)) ||
                    Number(this.formData.NDEFECT_QTY) < 0
                ) {
                    throw new Error('不良数必须是大于等于0的数字')
                }
                if (
                    isNaN(Number(this.formData.NDEFECT_RATE)) ||
                    Number(this.formData.NDEFECT_RATE) < 0 ||
                    Number(this.formData.NDEFECT_RATE) > 100
                ) {
                    throw new Error('不良率必须是0-100之间的数字')
                }
                if (
                    isNaN(Number(this.formData.NRESPONSE_TIME)) ||
                    Number(this.formData.NRESPONSE_TIME) < 0
                ) {
                    throw new Error('回复时效必须是大于等于0的数字')
                }

                // 检查数和不良数的逻辑验证
                if (
                    Number(this.formData.NDEFECT_QTY) >
                    Number(this.formData.NCHECK_QTY)
                ) {
                    throw new Error('不良数不能大于检查数')
                }

                this.loading = true

                // 先处理文件上传
                await this.handleUploadFiles()

                // 获取当前登录用户信息
                const userInfo = localStorage.getItem('userInfo')
                    ? JSON.parse(localStorage.getItem('userInfo'))
                    : {}

                // 构建提交数据
                const submitData = {
                    ...this.buildBaseSubmitData(Mode),
                    AttachList: [
                        ...this.AttachList.map((item) => ({
                            ...item,
                            CKIND: '01'
                        })),
                        ...this.tempActionAttachList.map((item) => ({
                            ...item,
                            CKIND: '02'
                        }))
                    ]
                }

                const res = await AddDefectiveData(submitData)
                if (res.code === 200 && res.data.Success) {
                    this.$message.success(Mode === 1 ? '保存成功' : '提交成功')
                    this.$emit('cancel')
                } else {
                    throw new Error(res.data.Content || res.msg)
                }
            } catch (error) {
                console.error('提交失败:', error)
                this.$message.error(error.message || '提交失败')
            } finally {
                this.loading = false
            }
        },

        // 获取发生地点
        getOccurPlace() {
            return this.formData.COCCUR_PLACE || ''
        },

        // 获取发生地点编号
        getOccurPlaceNo() {
            const placeNo = []
            const placeMap = {
                来料检验: '01',
                第三方转板: '02',
                生产过程: '03',
                目检: '04',
                客户投诉: '05',
                其他: '06',
                退货: '07'
            }
            for (let item of this.formData.COCCUR_PLACE) {
                placeNo.push(placeMap[item])
            }
            return placeNo.join(',') || ''
        },

        // 获取缺陷级别编号
        getDefectClassNo() {
            const classMap = {
                致命: '01',
                严重: '02',
                一般: '03'
            }
            return classMap[this.formData.CTIME_LEVEL] || ''
        },

        // 获取发生类型编号
        getOccurClassNo() {
            const classMap = {
                初次发生: '01',
                再次发生: '02'
            }
            return classMap[this.formData.COCCUR_TIMES] || ''
        },

        initFilteredLists() {
            this.filteredDeptList = this.deptList
            this.filteredUserList = this.userList
            this.filteredDefectLevelList = this.defectLevelList
        },

        // 获取责任工序列表
        async getProcessList() {
            try {
                const res = await GetProcessList()
                if (res.code === 200) {
                    const list = res.data.Datas || res.data || []
                    // 兼容后端字段大小写(CID/CPROCESS_NAME 或 cid/cprocess_name)
                    this.processList = list.map((item) => ({
                        cid: item.cid !== undefined ? item.cid : item.CID,
                        cprocess_name:
                            item.cprocess_name !== undefined
                                ? item.cprocess_name
                                : item.CPROCESS_NAME
                    }))
                }
            } catch (error) {
                console.error('获取责任工序列表失败:', error)
            }
        },

        filterDept(query) {
            if (query !== '') {
                this.filteredDeptList = this.deptList.filter((item) => {
                    return item.corg_name.toLowerCase().includes(query.toLowerCase())
                })
            } else {
                this.filteredDeptList = this.deptList
            }
        },

        filterUser(query) {
            if (query !== '') {
                this.filteredUserList = this.userList.filter((item) => {
                    return item.CDISPLAY_NAME.toLowerCase().includes(query.toLowerCase())
                })
            } else {
                this.filteredUserList = this.userList
            }
        },

        filterDefectLevel(query) {
            if (query !== '') {
                this.filteredDefectLevelList = this.defectLevelList.filter(
                    (item) => {
                        return item.label.toLowerCase().includes(query.toLowerCase())
                    }
                )
            } else {
                this.filteredDefectLevelList = this.defectLevelList
            }
        },

        // 构建基础提交数据
        buildBaseSubmitData(Mode) {
            const userInfo = localStorage.getItem('userInfo')
                ? JSON.parse(localStorage.getItem('userInfo'))
                : {}
            const selectedDept = this.deptList.find(
                (item) => item.corg_name === this.formData.CRECEIVE_DEPT
            )
            const selectedUser = this.userList.find(
                (item) => item.CDISPLAY_NAME === this.formData.CRECEIVE_PERSON
            )
            const respProcess = this.processList.find(
                (p) => String(p.cid || p.CID) === String(this.formData.CRESP_PROCESS_ID)
            )

            return {
                CID: this.formData.CID || 0,
                CINIT_DEPT_NO: userInfo?.CDEPT_NO || '03',
                CAPPLY_NAME: userInfo.CDISPLAY_NAME || '吴富德',
                CAPPLY_DATE: this.formData.CAPPLICANT_TIME,
                CNO: this.formData.CFORM_NO || '',
                CINIT_DEPT: this.formData.CSEND_DEPT || '',
                CRECE_DEPT_NO: selectedDept?.corg_no || '',
                CRECE_DEPT: this.formData.CRECEIVE_DEPT || '',
                CRECE_USER_NAME: selectedUser?.CUSER_NAME || '',
                CRECE_MAN: this.formData.CRECEIVE_PERSON || '',
                CREASON: this.formData.CSEND_REASON || '',
                CRISK_QTY: Number(this.formData.NRISK_QTY) || 0,
                CSAMPLE_QTY: Number(this.formData.NCHECK_QTY) || 0,
                CDEFECT_QTY: Number(this.formData.NDEFECT_QTY) || 0,
                CDEFECT_RATE: Number(this.formData.NDEFECT_RATE) || 0,
                COCCURRED_PLACE_NO: this.getOccurPlaceNo(),
                COCCURRED_PLACE: this.formData.COCCUR_PLACE.join(',') || '',
                CDC: this.formData.CDC || '',
                CDEFECT_CLASS_NO: this.getDefectClassNo(),
                CDEFECT_CLASS: this.formData.CTIME_LEVEL || '',
                COCCURRED_DATE: this.formData.COCCUR_DATE ? moment(this.formData.COCCUR_DATE).format('YYYY-MM-DD HH:mm:ss') : null,
                COCCURRED_CLASS_NO: this.getOccurClassNo(),
                COCCURRED_CLASS: this.formData.COCCUR_TIMES || '',
                CREPLY_TIME: Number(this.formData.NRESPONSE_TIME) || 0,
                CDEFECT_DESC: this.formData.CDEFECT_DESC || '',
                CRESP_PROCESS_ID: Number(this.formData.CRESP_PROCESS_ID) || 0,
                CRESP_PROCESS: respProcess ? respProcess.cprocess_name || respProcess.CPROCESS_NAME : '',
                CLEADERS: this.formData.CLEAD || '',
                CMEMBERS: this.formData.CMEMBERS || '',
                CCONTAINMENTS: this.formData.CTEMP_ACTION || '',
                COWNER: userInfo.CDISPLAY_NAME || '吴富德',
                COWNER_USER_NAME: userInfo.CUSER_NAME || '00010204',
                COWNER_DATE: this.formData.CAPPLICANT_TIME,
                Mode: Mode,
                RealName: userInfo.CDISPLAY_NAME || '吴富德',
                CUSER_CREATED: userInfo.CUSER_NAME || '00010204',
                ExamineNode: null,
                CKIND: '01',
                CDEFECTIVE_ID: this.data1.CID || 0,

                // 以下字段使用默认值
                CCHECK_MAN: '',
                CCHECK_USER_NAME: '',
                CCHECK_DATE: null,
                CAPPROVAL_MAN: '',
                CAPPROVAL_USER_NAME: '',
                CAPPROVAL_DATE: null,
                CEXAMINE_MAN: '',
                CEXAMINE_USER_NAME: '',
                CEXAMINE_DATE: null,
                CROOT_REASON: '',
                CROOT_REASON_MAN: '',
                CROOT_REASON_USER_NAME: '',
                CROOT_REASAON_DATE: null,
                CCAUSE_FOR_ESCAPE: '',
                CCAUSE_FOR_ESCAPE_MAN: '',
                CCAUSE_FOR_ESCAPE_USER_NAME: '',
                CCAUSE_FOR_ESCAPE_DATE: null,
                CSIMILAR_EFFECT: '',
                CLONG_COUNTERMEASURE: '',
                CLONG_COUNTERMEASURE_MAN: '',
                CLONG_COUNTERMEASURE_USER_NAME: '',
                CLONG_COUNTERMEASURE_DATE: null,
                CPREVENTIVE_ACTION: '',
                CPREVENTIVE_ACTION_MAN: '',
                CPREVENTIVE_ACTION_USER_NAME: '',
                CPREVENTIVE_ACTION_DATE: null,
                CMANAGER_APPROVAL_MAN: '',
                CMANAGER_APPROVAL_USER_NAME: '',
                CMANAGER_APPROVAL_DATE: null,
                CEFFECT_CONFIRM: '',
                CIS_UPDATE_FMEA: 'N',
                CIS_UPDATE_CONTROL: 'N',
                CCONFIRM_MAN: '',
                CCONFIRM_USER_NAME: '',
                CCONFIRM_DATE: null,
                CDIRECTOR_MAN: '',
                CDIRECTOR_USER_NAME: '',
                CDIRECTOR_DATE: null,
                CMANAGR_MAN: '',
                CMANGER_USER_NAME: '',
                CMANAGER_DATE: null,
                CCTO_MAN: '',
                CTO_USER_NAME: '',
                CTO_DATE: null
            }
        }
    }
}
</script>

<style lang="scss" scoped>
.CorrectivePreventiveActionAdd1 {
    height: 100%;
    padding: 8px;
    background-color: #fff;
    display: flex;
    flex-direction: column;
    font-size: 14px;

    .mt-10 {
        margin-top: 10px;
    }

    .page-header {
        margin-bottom: 8px;

        .title {
            text-align: center;
            font-size: 18px;
            font-weight: 600;
            color: #000000;
            margin-bottom: 4px;
        }

        .sub-header {
            display: flex;
            gap: 12px;
            padding: 0 8px;
            font-size: 16px;

            span {
                color: #303133;
                font-weight: 500;
            }
        }
    }

    .page-content {
        flex: 1;
        overflow-y: auto;

        .form-container {
            padding: 0 8px;

            .el-row {
                margin-bottom: 4px !important;

                &:last-child {
                    margin-bottom: 0;
                }

                .el-col {
                    padding-left: 2px !important;
                    padding-right: 2px !important;
                }
            }
        }
    }

    .checkbox-group {
        display: flex;
        flex-wrap: wrap;
        gap: 8px;
    }

    .remarks-section {
        padding: 0 8px;

        .remarks-title {
            font-size: 16px;
            color: #303133;
            margin-bottom: 8px;
            font-weight: 500;
        }

        .remarks-content {
            background: #fafafa;
            padding: 8px;
            border-radius: 4px;
            font-size: 14px;
            color: #606266;

            p {
                margin: 0;
                padding: 4px 0;
                line-height: 1.5;

                &:last-child {
                    padding-bottom: 0;
                }
            }
        }
    }

    .upload-container {
        .attach-list {
            margin-bottom: 4px;
            display: flex;
            flex-wrap: wrap;
            gap: 4px;

            .attach-tag {
                cursor: pointer;
                margin: 1px;

                &:hover {
                    color: #409eff;
                }
            }
        }
    }

    ::v-deep {
        .el-form {
            .el-form-item {
                margin-bottom: 4px !important;
            }

            .el-form-item__label {
                padding: 0 4px 0 0 !important;
                line-height: 32px !important;
                font-size: 14px;
                color: #303133;
                font-weight: 500;
            }

            .el-input__inner {
                height: 32px !important;
                line-height: 32px !important;
                padding: 0 8px !important;
                font-size: 14px;
            }

            .el-form-item__content {
                line-height: 32px !important;
            }

            .el-input,
            .el-select,
            .el-date-editor,
            .el-input-number,
            .el-textarea {
                width: 100% !important;
                font-size: 14px;
            }

            .el-select .el-input {
                width: 100% !important;
            }

            .el-textarea__inner {
                padding: 8px !important;
                font-size: 14px;
                min-height: 80px !important;
                line-height: 1.5;
            }

            .el-input-group__append {
                padding: 0 !important;

                .el-select {
                    margin: 0 !important;

                    .el-input {
                        width: 60px !important;

                        .el-input__inner {
                            border: none;
                            background-color: #f5f7fa;
                        }
                    }
                }
            }

            .el-upload--picture-card {
                width: 80px !important;
                height: 80px !important;
                line-height: 80px !important;
            }

            .el-upload-list--picture-card .el-upload-list__item {
                width: 80px !important;
                height: 80px !important;
            }

            .el-checkbox {
                font-size: 14px;

                .el-checkbox__label {
                    padding-left: 4px;
                    font-weight: normal;
                }
            }

            .el-tag {
                font-size: 14px;
            }
        }

        .el-form--mini .el-form-item__label {
            line-height: 32px !important;
            font-size: 14px;
        }

        .el-checkbox {
            margin-right: 0;
            font-size: 14px;

            .el-checkbox__label {
                padding-left: 4px;
            }
        }

        .el-tag {
            font-size: 14px;
        }
    }
}

.el-row .el-col-18 {
    .el-form-item {
        margin-bottom: 12px !important;

        .el-form-item__label {
            font-weight: 500;
        }
    }
}

.el-row .el-col-6 {
    .remarks-section {
        position: sticky;
        top: 0;

        .el-form-item__content {
            height: calc(100vh - 280px);
        }

        .remarks-content {
            height: 100% !important;
            overflow-y: auto;
        }
    }
}
</style>
