using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace FAVIS
{
    public partial class DB_MS_sql_Client
    {
        public string m_YearDateTime;
        public string m_MesYearDateTime;
        public string m_mesSendDatetime;
        public string m_MesTime;
        public string strCarType;
        public string strDataResult;
        public string strSequence;
        public int intSequence;
        public string strBodyNumber;
        public int tmpindex1;
        public int tmpindex2;

        // Sql 연결정보(서버:127.0.0.1, 포트:3535, 아이디:sa, 비밀번호 : password, db : member)
        //private static string connectionString = "server = 10.24.201.5,1433; uid = visionuser; pwd = PasswOrd; Database=VISION;";

        //private static string connectionString = "server = DESKTOP-0ELK0E6\\MSSQLSERVER01; uid = sa; pwd = 1234; Database = GMES;";
        private static string connectionString = "server = 127.0.0.1,1433; uid = sa; pwd = 1234; Database = GMES; TrustServerCertificate = True;";


        public void MsSqlDbOpen()
        {
            SqlConnection Conn = new SqlConnection(connectionString);
            
            try
            {

                m_YearDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");

                Conn.Open();
                Conn.Close();


                try
                {
                    CGlobal.m_GlobalLog.Write(m_YearDateTime  + " " + "Db Open Success");
                    Program.MainForm.PrintLog(m_YearDateTime  + " " + "Db Open Success");
                }
                catch (Exception e)
                {
                    CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Open Fail");
                    Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Open Fail");
                }


            }
            catch (Exception e)
            {
                //{"A network-related or instance-specific error occurred while establishing a connection to SQL Server. The server was not found or was not accessible. Verify that the instance name is correct and that SQL Server is configured to allow remote connections. (provider: TCP Provider, error: 0 - The remote computer refused the network connection.)"}
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Open Fail");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Open Fail");
            }
        }

       
        public string Left(string str, int Length)
        {
            if (str.Length < Length)
                Length = str.Length;

            return str.Substring(0, Length);
        }

        public string Right(string str, int Length)
        {
            if (str.Length < Length)
                Length = str.Length;

            return str.Substring(str.Length - Length, Length);
        }




        public void DB_Insert()
        {
            SqlConnection Conn = new SqlConnection(connectionString);
            SqlCommand up_cmd = new SqlCommand();

            up_cmd.Connection = Conn;

            try
            {
                up_cmd.CommandText = "Insert into [GMES].[dbo].[MES_IF_DATA](DEV_ID,SEND_DATE,SEND_SERIAL,DATA_SIZE,DATA_TYPE,RESULT_DATA,CREATE_TIME,CREATE_USER,FLAG) values(@DEV_ID,@SEND_DATE,@SEND_SERIAL,@DATA_SIZE,@DATA_TYPE,@RESULT_DATA,@CREATE_TIME,@CREATE_USER,@FLAG)";

                m_MesYearDateTime = DateTime.Now.ToString("yyyyMMdd");
                m_mesSendDatetime = DateTime.Now.ToString("yyyyMMddHHmmss");

                m_MesTime = DateTime.Now.ToString("HHmmss");

                // Car Type
                if(CGlobal.m_stReadDataAdd.nModelNum > 0)
                {
                    strCarType = Program.MainForm.m_Model[CGlobal.m_stReadDataAdd.nModelNum - 1].m_strName;
                }
                else
                {
                    strCarType = "0000";
                }

                // ProcessCode
                CGlobal.strProcessCode = "GS"; //Glass SUB
                CGlobal.m_strDataType = "QR";
                CGlobal.m_strCreateUser = "FAVIS";
                CGlobal.m_strFlag = "I";

                // Sequence
                strSequence = CGlobal.m_stReadDataAdd.strSeqNumber;
                if (strSequence == null || strSequence == "")
                {
                    strSequence = "1234";
                }

                // BodyNumber
                strBodyNumber = CGlobal.m_stReadDataAdd.strBodyNumber;
                if (strBodyNumber == null || strBodyNumber == "" )
                {
                    strBodyNumber = DateTime.Now.ToString("MMddHHmmss");
                }
                

                // Sequence
                tmpindex1 = strSequence.IndexOf("\0");
                // Sequence
                if (tmpindex1 == 0) // 찾으면
                {
                    strSequence = "1234";
                }
                if (tmpindex1 == 1) // 찾으면
                {
                    strSequence = "1234";
                }
                if (tmpindex1 > 0) // 찾으면
                {
                    strSequence = strSequence.Substring(0, tmpindex1 - 1);
                }
                
                //intSequence = Int32.Parse(strSequence);
                intSequence = Convert.ToInt16(strSequence);

                // BodyNumber
                tmpindex2 = strBodyNumber.IndexOf("\0"); //이게 안된네
                // BodyNumber
                if (tmpindex2 == 0) // 찾으면
                {
                    strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                }
                if (tmpindex2 == 1) // 찾으면
                {
                    strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                }
                if (tmpindex2 > 0) // 찾으면
                {
                    strBodyNumber = strBodyNumber.Substring(0, tmpindex2 - 1);
                }

                CGlobal.m_stReadDataAdd.strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");

                // Result 
                strDataResult = strCarType + ";" + strBodyNumber + ";" + CGlobal.strProcessCode + ";" + strSequence + ";" + m_MesYearDateTime + ";" + m_MesTime + ";" +
                    m_YearDateTime + ";" + CGlobal.m_strTotalOkNg + ";" + CGlobal.m_DeviceOkNg + ";" + Program.MainForm.m_nCountTotal_Today + ";" + Program.MainForm.m_nCountNg_Today;

                CGlobal.m_intDataSize = strDataResult.Length;

                up_cmd.Parameters.AddWithValue("@DEV_ID", CGlobal.m_strDeviceId);
                up_cmd.Parameters.AddWithValue("@SEND_DATE", m_mesSendDatetime);
                up_cmd.Parameters.AddWithValue("@SEND_SERIAL", intSequence);
                up_cmd.Parameters.AddWithValue("@DATA_SIZE", CGlobal.m_intDataSize);
                up_cmd.Parameters.AddWithValue("@DATA_TYPE", CGlobal.m_strDataType);
                up_cmd.Parameters.AddWithValue("@RESULT_DATA", strDataResult);     // "AB;H7F 251916;GS;2878;20231011135915;135915;20231011135813;P;P;129;0"
                up_cmd.Parameters.AddWithValue("@CREATE_TIME", m_mesSendDatetime);
                up_cmd.Parameters.AddWithValue("@CREATE_USER", CGlobal.m_strCreateUser);
                up_cmd.Parameters.AddWithValue("@FLAG", CGlobal.m_strFlag);

                Conn.Open();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Open Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Open Success ");

                up_cmd.ExecuteNonQuery();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Insert Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Insert Success ");

                Conn.Close();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Close Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Close Success ");
            }
            catch (Exception e)
            {
                Conn.Close();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Error Db Close Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Error Db Close Success ");

                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Insert Fail " + e.ToString());
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Insert Fail " + e.ToString());
            }
        }
    }
}