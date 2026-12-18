using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClassicErpMainV2.Models
{
    public class SYSUSERPARA
    {
        public  string LOCA { get; set; }
        public  int POLICYNO { get; set; }
        public  DateTime POLICYDATE { get; set; }
        public  int MINPWDLENGTH { get; set; }
        public  int MAXPWDLENGTH { get; set; }
        public  string PWDNULLABLE { get; set; }
        public int NOOFSPCHINPWD { get; set; }
        public  int NOOFNUMINPWD { get; set; }
        public int NOOFTXTINPWD { get; set; }
        public int PWDRNWLLOCK { get; set; }
        public int PWDVALIDDAYS { get; set; }
        public int PWDNOLOGDAYS { get; set; }
        public string PWDREUSETAG { get; set; }
        public int PWDRESUEAFTER { get; set; }
        public int PWDKEEPHISTORY { get; set; }
        public string DEFAULTPWD { get; set; }
        public int LOGINATTEMPT { get; set; }
        public string FORCEPWDCHANGE { get; set; }
        public  int PWDCHANGEWARN { get; set; }
        public  string VWINDOWUSER { get; set; }
        public  string VNEWUSER { get; set; }
        public  int NOACTIONTIME { get; set; }
        public  string GSERVERNAME { get; set; }
        public  string NAME { get; set; }
        public  string LOCATION { get; set; }
    }
}