using System;
using System.Collections.Generic;
using System.Text;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Dto
{
    /// <summary>
    /// 错误消息类
    /// </summary>
    public static class ApiMessage
    {
       
        /// <summary>
        /// 成功消息
        /// </summary>
        public static class Success
        {
            public const bool resStatus = true;
            public const string Code = "10100";
            public const string Msg = "接口调用成功";
        }

        public static class Serviceless
        {
            public const int Code = 20000;
            public const string Msg = "服务不可用";

            public static class ISP
            {
                public const int Code = 200100;
                public const string Msg = "服务暂不可用（业务系统不可用）";
            }

            public static class AOP
            {
                public const int Code = 200100;
                public const string Msg = "服务暂不可用（网关自身的未知错误）";
            }
        }

        public static class Auth
        {
            public const int Code = 20001;
            public const string Msg = "授权权限不足";

            public static class Invalid_auth_token
            {
                public const int Code = 20101;
                public const string Msg = "无效的访问令牌";
            }

            public static class Auth_token_time_out
            {
                public const int Code = 20102;
                public const string Msg = "访问令牌已过期";
            }

            public static class Invalid_app_auth_token
            {
                public const int Code = 20103;
                public const string Msg = "无效的应用授权令牌";
            }

        }

        public static class MissParameter
        {
            public const int Code = 40001;
            public const string Msg = "缺少必选参数";

            public static class Missing_Method
            {
                public const int Code = 40101;
                public const string Msg = "缺少方法名参数";
            }

            public static class Missing_Signature
            {
                public const int Code = 40102;
                public const string Msg = "缺少签名参数";
            }

            public static class Missing_Signature_Type
            {
                public const int Code = 40103;
                public const string Msg = "缺少签名类型参数";
            }

            public static class Missing_App_Id
            {
                public const int Code = 40104;
                public const string Msg = "缺少appId参数";
            }

            public static class Missing_Timestamp
            {
                public const int Code = 40105;
                public const string Msg = "缺少时间戳参数";
            }

            public static class Missing_Version
            {
                public const int Code = 40106;
                public const string Msg = "缺少版本参数";
            }
        }

        public static class InvalidParameter
        {
            public const int Code = 40002;
            public const string Msg = "非法的参数";

            public static class Invalid_Parameter
            {
                public const int Code = 40002001;
                public const string Msg = "参数无效";
            }

            public static class Upload_Fail
            {
                public const int Code = 40002002;
                public const string Msg = "文件上传失败";
            }

            public static class Invalid_File_Extension
            {
                public const int Code = 40002003;
                public const string Msg = "文件扩展名无效";
            }

            public static class Invalid_File_Size
            {
                public const int Code = 40002004;
                public const string Msg = "文件大小无效";
            }

            public static class Invalid_Method
            {
                public const int Code = 40002005;
                public const string Msg = "不存在的方法名";
            }

            public static class Invalid_Format
            {
                public const int Code = 40002006;
                public const string Msg = "无效的数据格式";
            }

        }

        public static class BusinessFailed
        {
            public const int SubCode = 40004;
            public const string Msg = "操作出现异常，请联系管理员";

            public static class VerificationFailed
            {
                public const int SubCode = 40005;
                public const string Msg = "数据校验错误，请检查数据必要项与格式！";
            }

            public static class ApplyFailed
            {
                public const int SubCode = 40006;
                public const string Msg = "业务申请异常！";
            }

            public static class ApplyRepeat
            {
                public const int SubCode = 40007;
                public const string Msg = "业务申请重复！";
            }

            public static class ModifyFailed
            {
                public const int SubCode = 40008;
                public const string Msg = "业务修改异常！";
            }

            public static class AcceptFailed
            {
                public const int SubCode = 40009;
                public const string Msg = "业务修改异常！";
            }

            public static class ViewFailed
            {
                public const int SubCode = 40010;
                public const string Msg = "业务明细异常！";
            }

            public static class NotApprovedFailed
            {
                public const int SubCode = 40011;
                public const string Msg = "不通过审核操作异常！";
            }

            public static class ApprovedFailed
            {
                public const int SubCode = 40012;
                public const string Msg = "审核操作异常！";
            }

            public static class FindFailed
            {
                public const int SubCode = 40013;
                public const string Msg = "查找操作异常！";
            }

            public static class DBExecuteFailed
            {
                public const int SubCode = 40014;
                public const string Msg = "数据操作异常！";
            }
        }

        public static class RevokeGrant
        {
            public const int Code = 40006;
            public const string Msg = "权限不足";
        }
    }
}