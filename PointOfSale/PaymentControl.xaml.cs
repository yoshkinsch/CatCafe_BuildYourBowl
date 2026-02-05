using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BuildYourBowl.Data;
using System.IO;

namespace BuildYourBowl.PointOfSale
{
    /// <summary>
    /// Interaction logic for PaymentControl.xaml
    /// </summary>
    public partial class PaymentControl : UserControl
    {
        public PaymentControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Prints the Receipt into the receipts.txt folder
        /// </summary>
        /// <param name="sender">Object Sending</param>
        /// <param name="e">RoutedEventArgs</param>
        private void FinalPayment(object sender, RoutedEventArgs e)
        {
            if(DataContext is PaymentViewModel order)
            {
                string receipt = order.Receipt;
                File.AppendAllText("receipts.txt", receipt);

                MessageBox.Show("Receipt Printed. Click OK to start a new order.");

                if (Application.Current.MainWindow is MainWindow main)
                {
                    main.ResetOrder();
                }
            }
        }
    }
}
