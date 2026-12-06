using System;
namespace ClinicManagement.BO.CL
{
    public partial class Appointments
    {
        #region Member Variables

        private string strAppointmentID = string.Empty;
        private int intStoreID = 0;
        private int intSerialNo = 0;
        private int intCustomerID = 0;
        private DateTime dteAppointmentDate;
        private TimeSpan tspStartTime;
        private TimeSpan? tspEndTime;
        private int intDoctorID = 0;
        private int intDepartmentID = 0;
        private int intServiceID = 0;
        private string strReason = string.Empty;
        private string strNote = string.Empty;
        private byte bytStatus = 0;
        private byte bytSource = 0;
        private DateTime? dteConfirmedDate;
        private DateTime? dteCancelledDate;
        private string strCancelReason = string.Empty;
        private int intCreatedUser = 0;
        private DateTime dteCreatedDate;
        private int intUpdatedUser = 0;
        private DateTime? dteUpdatedDate;
        private bool bolIsDeleted = false;
        private int intDeletedUser = 0;
        private DateTime? dteDeletedDate;

        private string strCreatedUserName = string.Empty;
        private string strUpdatedUserName = string.Empty;
        private string strDeletedUserName = string.Empty;

        #endregion

        #region Properties

        /// <summary>
        /// AppointmentID
        /// </summary>
        public string AppointmentID
        {
            get { return strAppointmentID; }
            set { strAppointmentID = value; }
        }

        /// <summary>
        /// StoreID
        /// </summary>
        public int StoreID
        {
            get { return intStoreID; }
            set { intStoreID = value; }
        }

        /// <summary>
        /// SerialNo
        /// </summary>
        public int SerialNo
        {
            get { return intSerialNo; }
            set { intSerialNo = value; }
        }

        /// <summary>
        /// CustomerID
        /// </summary>
        public int CustomerID
        {
            get { return intCustomerID; }
            set { intCustomerID = value; }
        }

        /// <summary>
        /// AppointmentDate
        /// </summary>
        public DateTime AppointmentDate
        {
            get { return dteAppointmentDate; }
            set { dteAppointmentDate = value; }
        }

        /// <summary>
        /// StartTime
        /// </summary>
        public TimeSpan StartTime
        {
            get { return tspStartTime; }
            set { tspStartTime = value; }
        }

        /// <summary>
        /// EndTime
        /// </summary>
        public TimeSpan? EndTime
        {
            get { return tspEndTime; }
            set { tspEndTime = value; }
        }

        /// <summary>
        /// DoctorID
        /// </summary>
        public int DoctorID
        {
            get { return intDoctorID; }
            set { intDoctorID = value; }
        }

        /// <summary>
        /// DepartmentID
        /// </summary>
        public int DepartmentID
        {
            get { return intDepartmentID; }
            set { intDepartmentID = value; }
        }

        /// <summary>
        /// ServiceID
        /// </summary>
        public int ServiceID
        {
            get { return intServiceID; }
            set { intServiceID = value; }
        }

        /// <summary>
        /// Reason
        /// </summary>
        public string Reason
        {
            get { return strReason; }
            set { strReason = value; }
        }

        /// <summary>
        /// Note
        /// </summary>
        public string Note
        {
            get { return strNote; }
            set { strNote = value; }
        }

        /// <summary>
        /// Status
        /// </summary>
        public byte Status
        {
            get { return bytStatus; }
            set { bytStatus = value; }
        }

        /// <summary>
        /// Source
        /// </summary>
        public byte Source
        {
            get { return bytSource; }
            set { bytSource = value; }
        }

        /// <summary>
        /// ConfirmedDate
        /// </summary>
        public DateTime? ConfirmedDate
        {
            get { return dteConfirmedDate; }
            set { dteConfirmedDate = value; }
        }

        /// <summary>
        /// CancelledDate
        /// </summary>
        public DateTime? CancelledDate
        {
            get { return dteCancelledDate; }
            set { dteCancelledDate = value; }
        }

        /// <summary>
        /// CancelReason
        /// </summary>
        public string CancelReason
        {
            get { return strCancelReason; }
            set { strCancelReason = value; }
        }

        /// <summary>
        /// CreatedUser
        /// </summary>
        public int CreatedUser
        {
            get { return intCreatedUser; }
            set { intCreatedUser = value; }
        }

        /// <summary>
        /// CreatedDate
        /// </summary>
        public DateTime CreatedDate
        {
            get { return dteCreatedDate; }
            set { dteCreatedDate = value; }
        }

        /// <summary>
        /// UpdatedUser
        /// </summary>
        public int UpdatedUser
        {
            get { return intUpdatedUser; }
            set { intUpdatedUser = value; }
        }

        /// <summary>
        /// UpdatedDate
        /// </summary>
        public DateTime? UpdatedDate
        {
            get { return dteUpdatedDate; }
            set { dteUpdatedDate = value; }
        }

        /// <summary>
        /// IsDeleted
        /// </summary>
        public bool IsDeleted
        {
            get { return bolIsDeleted; }
            set { bolIsDeleted = value; }
        }

        /// <summary>
        /// DeletedUser
        /// </summary>
        public int DeletedUser
        {
            get { return intDeletedUser; }
            set { intDeletedUser = value; }
        }

        /// <summary>
        /// DeletedDate
        /// </summary>
        public DateTime? DeletedDate
        {
            get { return dteDeletedDate; }
            set { dteDeletedDate = value; }
        }

        /// <summary>
        /// CreatedUserName
        /// </summary>
        public string CreatedUserName
        {
            get { return strCreatedUserName; }
            set { strCreatedUserName = value; }
        }

        /// <summary>
        /// UpdatedUserName
        /// </summary>
        public string UpdatedUserName
        {
            get { return strUpdatedUserName; }
            set { strUpdatedUserName = value; }
        }

        /// <summary>
        /// DeletedUserName
        /// </summary>
        public string DeletedUserName
        {
            get { return strDeletedUserName; }
            set { strDeletedUserName = value; }
        }

        #endregion

        #region Column Names

        public const String colAppointmentID = "AppointmentID";
        public const String colStoreID = "StoreID";
        public const String colSerialNo = "SerialNo";
        public const String colCustomerID = "CustomerID";
        public const String colAppointmentDate = "AppointmentDate";
        public const String colStartTime = "StartTime";
        public const String colEndTime = "EndTime";
        public const String colDoctorID = "DoctorID";
        public const String colDepartmentID = "DepartmentID";
        public const String colServiceID = "ServiceID";
        public const String colReason = "Reason";
        public const String colNote = "Note";
        public const String colStatus = "Status";
        public const String colSource = "Source";
        public const String colConfirmedDate = "ConfirmedDate";
        public const String colCancelledDate = "CancelledDate";
        public const String colCancelReason = "CancelReason";
        public const String colCreatedUser = "CreatedUser";
        public const String colCreatedDate = "CreatedDate";
        public const String colUpdatedUser = "UpdatedUser";
        public const String colUpdatedDate = "UpdatedDate";
        public const String colIsDeleted = "IsDeleted";
        public const String colDeletedUser = "DeletedUser";
        public const String colDeletedDate = "DeletedDate";

        public const String colCreatedUserName = "CreatedUserName";
        public const String colUpdatedUserName = "UpdatedUserName";
        public const String colDeletedUserName = "DeletedUserName";

        #endregion
    }
}