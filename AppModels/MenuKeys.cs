 
namespace AppModels
{
    public static class MenuKeys
    {
        public const int Dashboard = 100;
        public const int SalesDashboard = 101;

        // User & Roles 
        public const int UserMaster = 200;
        public const int AssociateList = 201;
        public const int ChangeSponsor = 202;
        public const int FranchiseList = 203;

        // Plot Master
        public const int PlotMaster = 300;
        public const int EMIManagement = 301;
        public const int EMICalculator = 302;
        public const int ProjectList = 303;
        public const int PhaseList = 304;
        public const int AreaList = 305;
        public const int PlotDetails = 306;
        public const int BookedPlotDetails = 307;
        public const int EMIPlotDetails = 307;


        // Invoicing System
        public const int InvoicingSystem = 400;
        public const int GenerateUserInvoice = 401;
        public const int UserInvoiceList = 402;
        public const int UserOrderList = 403;
        public const int FranchiseInvoiceList = 404;
        public const int FranchiseOrderList = 405;


        // Payout System
        public const int PayoutSystem = 500;
        public const int GeneratePayout = 501;
        public const int PayoutPeriod = 502;
        public const int PayoutDispatch = 503;
        public const int UserIncomeDetails = 504;


        // Master Reports
        public const int MasterReports = 600;
        public const int EnquiryDetails = 601;


        // Reports
        public const int Reports = 700;
        public const int ProfitLossReports = 701;


        // Product Master
        public const int ProductMaster = 800;
        public const int BatchList = 801;
        public const int CategoryList = 802;
        public const int ProductList = 803;
        public const int ProductStock = 804;


        // Vendor Master
        public const int VendorMaster = 900;
        public const int VendorList = 901;
        public const int VendorGeneratePurchaseOrder = 902;
        public const int VendorProduPurchaseOrderListctList = 903;


        // Wallet Master
        public const int WalletMaster = 1000;
        public const int UserWalletRequest = 1001;
        public const int CompanyWalletTrans = 1002;
        public const int PayoutWalletTrans = 1003;


        // Permission
        public const int Permission = 1100;
        public const int AccessPermission = 1101;
        public const int SubAdminList = 1102; 

    }

    public class AssignPermissionVM
    {
        public int? uid { get; set; }
        public string? menu_keys { get; set; }
    }
}
