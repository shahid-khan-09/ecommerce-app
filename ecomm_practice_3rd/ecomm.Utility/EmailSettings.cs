using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.Utility
{
    //Email Sending Logic
    public class EmailSettings
    {
        public string PrimaryDomain { get; set; }  //Address of SMTP (eg: abc@gmail.com)
        public int PrimaryPort { get; set; }   // use port no. to connect with gmail through tls and ssl
        public string SecondaryDomain { get; set; }  //if primary server don't respond so it is the backup server
        public int SecondaryPort { get; set; }  //backup port no.
        public string UsernameEmail { get; set; }   //email used for login
        public string UsernamePassword { get; set; } //logged in email's password
        public string FromEmail { get; set; }  //show (UsernameEmail) to receiver
        public string ToEmail { get; set; }   // address of receiver
        public string CcEmail { get; set; }

    }
}
