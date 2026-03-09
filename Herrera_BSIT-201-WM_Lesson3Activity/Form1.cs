using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Herrera_BSIT_201_WM_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] programs = {
                "Bachelor of Science in Medical Technology",
                "Bachelor of Science in Pharmacy",
                "Bachelor of Science in Radiologic Technology",
                "Bachelor of Science in Biology",
                "Bachelor of Science in Psychology",
                "Bachelor of Science in Accountancy",
                "Bachelor of Science in Management Accounting",
                "Bachelor of Science in Business Administration major in Human Resource Development Management",
                "Bachelor of Science in Business Administration major in Marketing Management",
                "Bachelor of Science in Business Administration major in Operations Management",
                "Bachelor of Science in Customs Administration",
                "Bachelor of Science in Entrepreneurship",
                "Bachelor of Science in Real Estate Management",
                "Bachelor of Science in Architecture",
                "Bachelor of Science in Aeronautical Engineering",
                "Bachelor of Science in Civil Engineering with specialization in Construction Engineering & Management",
                "Bachelor of Science in Civil Engineering with specialization in Structural Engineering",
                "Bachelor of Science in Computer Engineering",
                "Bachelor of Science in Electrical Engineering",
                "Bachelor of Science in Electronics Engineering",
                "Bachelor of Science in Industrial Engineering",
                "Bachelor of Science in Mechanical Engineering",
                "Bachelor of Science in Computer Science with specialization in Data Science",
                "Bachelor of Science in Computer Science with specialization in Software Engineering",
                "Bachelor of Science in Information Technology with specialization in Network and Information Security",
                "Bachelor of Science in Information Technology with specialization in Web and Mobile Technology",
                "Bachelor of Library and Information Science",
                "Bachelor of Science in International Travel and Tourism Management",
                "Bachelor of Science in International Travel and Tourism Management with specialization in Health and Wellness",
                "Bachelor of Science in International Hospitality Management, with a specialization in Cruise Line Operations in Culinary Arts",
                "Bachelor of Science in International Hospitality Management, with a specialization in Cruise Line Operations in Hotel Services",
                "Bachelor of Science in International Hospitality Management, with a specialization in Culinary Arts and Kitchen Operations",
                "Bachelor of Science in International Hospitality Management, with a specialization in Hotel and Restaurant Administration",
                "Bachelor of Science in Nursing"
        };
        string[] YearLevel = { "1st Year", "2nd Year", "3rd Year", "4th Year" };
        string[] Scholarships = { "JPL Scholarship", "Alumni Discount", "Sibling Discount" };
        string[] MOP = { "Installment" };
        public const int lecturefee = 1500;
        public const int laboratoryfee = 2500;
        public const int ciscolabfee = 4500;
        public const int exambookletfee = 450;
        public const int sapfee = 2000;
        public const int downpayment = 8000;
        public static string MoP = "Installment";

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 8; i++)
            {
                dataGridView1.Rows.Add(i.ToString());
            }
            cbProgram.Items.AddRange(programs);
            cbYearLevel.Items.AddRange(YearLevel);
            cbScholarships.Items.AddRange(Scholarships);
            cbModeOfPayment.Items.AddRange(MOP);
        }

        private void tbLecUnit1_TextChanged(object sender, EventArgs e)
        {
            int lecUnit1 = int.TryParse(tbLecUnit1.Text, out lecUnit1) ? lecUnit1 : 0;
            int labUnit1 = int.TryParse(tbLabUnit1.Text, out labUnit1) ? labUnit1 : 0;
            tbCredUnit1.Text = (lecUnit1 + labUnit1).ToString();
        }

        private void tbLabUnit1_TextChanged(object sender, EventArgs e)
        {
            int lecUnit1 = int.TryParse(tbLecUnit1.Text, out lecUnit1) ? lecUnit1 : 0;
            int labUnit1 = int.TryParse(tbLabUnit1.Text, out labUnit1) ? labUnit1 : 0;
            tbCredUnit1.Text = (lecUnit1 + labUnit1).ToString();
        }

        private void tbLecUnit2_TextChanged(object sender, EventArgs e)
        {
            int lecUnit2 = int.TryParse(tbLecUnit2.Text, out lecUnit2) ? lecUnit2 : 0;
            int labUnit2 = int.TryParse(tbLabUnit2.Text, out labUnit2) ? labUnit2 : 0;
            tbCredUnit2.Text = (lecUnit2 + labUnit2).ToString();
        }

        private void tbLabUnit2_TextChanged(object sender, EventArgs e)
        {
            int lecUnit2 = int.TryParse(tbLecUnit2.Text, out lecUnit2) ? lecUnit2 : 0;
            int labUnit2 = int.TryParse(tbLabUnit2.Text, out labUnit2) ? labUnit2 : 0;
            tbCredUnit2.Text = (lecUnit2 + labUnit2).ToString();
        }

        private void tbLecUnit3_TextChanged(object sender, EventArgs e)
        {
            int lecUnit3 = int.TryParse(tbLecUnit3.Text, out lecUnit3) ? lecUnit3 : 0;
            int labUnit3 = int.TryParse(tbLabUnit3.Text, out labUnit3) ? labUnit3 : 0;
            tbCredUnit3.Text = (lecUnit3 + labUnit3).ToString();
        }

        private void tbLabUnit3_TextChanged(object sender, EventArgs e)
        {
            int lecUnit3 = int.TryParse(tbLecUnit3.Text, out lecUnit3) ? lecUnit3 : 0;
            int labUnit3 = int.TryParse(tbLabUnit3.Text, out labUnit3) ? labUnit3 : 0;
            tbCredUnit3.Text = (lecUnit3 + labUnit3).ToString();
        }

        private void tbLecUnit4_TextChanged(object sender, EventArgs e)
        {
            int lecUnit4 = int.TryParse(tbLecUnit4.Text, out lecUnit4) ? lecUnit4 : 0;
            int labUnit4 = int.TryParse(tbLabUnit4.Text, out labUnit4) ? labUnit4 : 0;
            tbCredUnit4.Text = (lecUnit4 + labUnit4).ToString();
        }

        private void tbLabUnit4_TextChanged(object sender, EventArgs e)
        {
            int lecUnit4 = int.TryParse(tbLecUnit4.Text, out lecUnit4) ? lecUnit4 : 0;
            int labUnit4 = int.TryParse(tbLabUnit4.Text, out labUnit4) ? labUnit4 : 0;
            tbCredUnit4.Text = (lecUnit4 + labUnit4).ToString();
        }

        private void tbLecUnit5_TextChanged(object sender, EventArgs e)
        {
            int lecUnit5 = int.TryParse(tbLecUnit5.Text, out lecUnit5) ? lecUnit5 : 0;
            int labUnit5 = int.TryParse(tbLabUnit5.Text, out labUnit5) ? labUnit5 : 0;
            tbCredUnit5.Text = (lecUnit5 + labUnit5).ToString();
        }

        private void tbLabUnit5_TextChanged(object sender, EventArgs e)
        {
            int lecUnit5 = int.TryParse(tbLecUnit5.Text, out lecUnit5) ? lecUnit5 : 0;
            int labUnit5 = int.TryParse(tbLabUnit5.Text, out labUnit5) ? labUnit5 : 0;
            tbCredUnit5.Text = (lecUnit5 + labUnit5).ToString();
        }

        private void tbLecUnit6_TextChanged(object sender, EventArgs e)
        {
            int lecUnit6 = int.TryParse(tbLecUnit6.Text, out lecUnit6) ? lecUnit6 : 0;
            int labUnit6 = int.TryParse(tbLabUnit6.Text, out labUnit6) ? labUnit6 : 0;
            tbCredUnit6.Text = (lecUnit6 + labUnit6).ToString();
        }

        private void tbLabUnit6_TextChanged(object sender, EventArgs e)
        {
            int lecUnit6 = int.TryParse(tbLecUnit6.Text, out lecUnit6) ? lecUnit6 : 0;
            int labUnit6 = int.TryParse(tbLabUnit6.Text, out labUnit6) ? labUnit6 : 0;
            tbCredUnit6.Text = (lecUnit6 + labUnit6).ToString();
        }

        private void tbLecUnit7_TextChanged(object sender, EventArgs e)
        {
            int lecUnit7 = int.TryParse(tbLecUnit7.Text, out lecUnit7) ? lecUnit7 : 0;
            int labUnit7 = int.TryParse(tbLabUnit7.Text, out labUnit7) ? labUnit7 : 0;
            tbCredUnit7.Text = (lecUnit7 + labUnit7).ToString();
        }

        private void tbLabUnit7_TextChanged(object sender, EventArgs e)
        {
            int lecUnit7 = int.TryParse(tbLecUnit7.Text, out lecUnit7) ? lecUnit7 : 0;
            int labUnit7 = int.TryParse(tbLabUnit7.Text, out labUnit7) ? labUnit7 : 0;
            tbCredUnit7.Text = (lecUnit7 + labUnit7).ToString();
        }

        public static void CalculateTotalCredUnit(TextBox tbCredUnit1, TextBox tbCredUnit2, TextBox tbCredUnit3, TextBox tbCredUnit4, TextBox tbCredUnit5, TextBox tbCredUnit6, TextBox tbCredUnit7, TextBox tbTotalCredUnit)
        {
            int totalCredUnit = 0;
            totalCredUnit += int.TryParse(tbCredUnit1.Text, out int credUnit1) ? credUnit1 : 0;
            totalCredUnit += int.TryParse(tbCredUnit2.Text, out int credUnit2) ? credUnit2 : 0;
            totalCredUnit += int.TryParse(tbCredUnit3.Text, out int credUnit3) ? credUnit3 : 0;
            totalCredUnit += int.TryParse(tbCredUnit4.Text, out int credUnit4) ? credUnit4 : 0;
            totalCredUnit += int.TryParse(tbCredUnit5.Text, out int credUnit5) ? credUnit5 : 0;
            totalCredUnit += int.TryParse(tbCredUnit6.Text, out int credUnit6) ? credUnit6 : 0;
            totalCredUnit += int.TryParse(tbCredUnit7.Text, out int credUnit7) ? credUnit7 : 0;
            tbTotalCredUnit.Text = totalCredUnit.ToString();
        }

        private void tbCredUnit1_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(tbCredUnit1, tbCredUnit2, tbCredUnit3, tbCredUnit4, tbCredUnit5, tbCredUnit6, tbCredUnit7, tbTotalCredUnit);
        }

        private void tbCredUnit2_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(tbCredUnit1, tbCredUnit2, tbCredUnit3, tbCredUnit4, tbCredUnit5, tbCredUnit6, tbCredUnit7, tbTotalCredUnit);
        }

        private void tbCredUnit3_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(tbCredUnit1, tbCredUnit2, tbCredUnit3, tbCredUnit4, tbCredUnit5, tbCredUnit6, tbCredUnit7, tbTotalCredUnit);
        }

        private void tbCredUnit4_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(tbCredUnit1, tbCredUnit2, tbCredUnit3, tbCredUnit4, tbCredUnit5, tbCredUnit6, tbCredUnit7, tbTotalCredUnit);
        }

        private void tbCredUnit5_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(tbCredUnit1, tbCredUnit2, tbCredUnit3, tbCredUnit4, tbCredUnit5, tbCredUnit6, tbCredUnit7, tbTotalCredUnit);
        }

        private void tbCredUnit6_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(tbCredUnit1, tbCredUnit2, tbCredUnit3, tbCredUnit4, tbCredUnit5, tbCredUnit6, tbCredUnit7, tbTotalCredUnit);
        }

        private void tbCredUnit7_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(tbCredUnit1, tbCredUnit2, tbCredUnit3, tbCredUnit4, tbCredUnit5, tbCredUnit6, tbCredUnit7, tbTotalCredUnit);
        }

        private void btnComputeFees_Click(object sender, EventArgs e)
        {
            int totalLecUnits = 0;
            totalLecUnits += int.TryParse(tbLecUnit1.Text, out int lecUnit1) ? lecUnit1 : 0;
            totalLecUnits += int.TryParse(tbLecUnit2.Text, out int lecUnit2) ? lecUnit2 : 0;
            totalLecUnits += int.TryParse(tbLecUnit3.Text, out int lecUnit3) ? lecUnit3 : 0;
            totalLecUnits += int.TryParse(tbLecUnit4.Text, out int lecUnit4) ? lecUnit4 : 0;
            totalLecUnits += int.TryParse(tbLecUnit5.Text, out int lecUnit5) ? lecUnit5 : 0;
            totalLecUnits += int.TryParse(tbLecUnit6.Text, out int lecUnit6) ? lecUnit6 : 0;
            totalLecUnits += int.TryParse(tbLecUnit7.Text, out int lecUnit7) ? lecUnit7 : 0;

            int totaltuitionfee = totalLecUnits * lecturefee;
            tbTotalTuitionFee.Text = totaltuitionfee.ToString();

            int totalLabUnits = 0;
            totalLabUnits += int.TryParse(tbLabUnit1.Text, out int labUnit1) ? labUnit1 : 0;
            totalLabUnits += int.TryParse(tbLabUnit2.Text, out int labUnit2) ? labUnit2 : 0;
            totalLabUnits += int.TryParse(tbLabUnit3.Text, out int labUnit3) ? labUnit3 : 0;
            totalLabUnits += int.TryParse(tbLabUnit4.Text, out int labUnit4) ? labUnit4 : 0;
            totalLabUnits += int.TryParse(tbLabUnit5.Text, out int labUnit5) ? labUnit5 : 0;
            totalLabUnits += int.TryParse(tbLabUnit6.Text, out int labUnit6) ? labUnit6 : 0;
            totalLabUnits += int.TryParse(tbLabUnit7.Text, out int labUnit7) ? labUnit7 : 0;

            int comLabFee = totalLabUnits * laboratoryfee;
            tbComLabFee.Text = comLabFee.ToString();

            tbSapFee.Text = sapfee.ToString();
            tbCiscoLabFee.Text = ciscolabfee.ToString();
            tbExamBookletFee.Text = exambookletfee.ToString();

            int totalOthFee = comLabFee + sapfee + ciscolabfee + exambookletfee;
            tbTotalOthFee.Text = totalOthFee.ToString();

            tbMiscellaneousFee.Text = totalOthFee.ToString();

            int totaltuitionandfees = totaltuitionfee + totalOthFee;
            tbTotalTuitionAndFees.Text = totaltuitionandfees.ToString();

            tbModeOfPayment.Text = cbModeOfPayment.SelectedItem?.ToString() ?? MoP;
            tbInstallmentCharge.Text = "0";
            tbDownpayment.Text = downpayment.ToString();

            double beforeinstallmentdivision = totaltuitionandfees - downpayment;
            double afterinstallmentdivision = beforeinstallmentdivision / 3;
            double firstinstallment = Math.Round(afterinstallmentdivision, 1);
            double secondinstallment = Math.Round(afterinstallmentdivision, 1);
            double thirdinstallment = beforeinstallmentdivision - (firstinstallment + secondinstallment);
            tb1stInstallment.Text = firstinstallment.ToString();
            tb2ndInstallment.Text = secondinstallment.ToString();
            tb3rdInstallment.Text = thirdinstallment.ToString();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClearStudentInformation_Click(object sender, EventArgs e)
        {
            tbStudentName.Clear();
            cbProgram.SelectedIndex = -1;
            tbStudentNo.Clear();
            cbYearLevel.SelectedIndex = -1;
            cbScholarships.SelectedIndex = -1;
            cbModeOfPayment.SelectedIndex = -1;
        }

        private void btnClearScheduleOfCourses_Click(object sender, EventArgs e)
        {
            tbCourseCode1.Clear();
            tbSection1.Clear();
            tbDescription1.Clear();
            tbLecUnit1.Clear();
            tbLabUnit1.Clear();
            tbCredUnit1.Clear();
            tbTime1.Clear();
            tbDay1.Clear();
            tbRoom1.Clear();
            tbCourseCode2.Clear();
            tbSection2.Clear();
            tbDescription2.Clear();
            tbLecUnit2.Clear();
            tbLabUnit2.Clear();
            tbCredUnit2.Clear();
            tbTime2.Clear();
            tbDay2.Clear();
            tbRoom2.Clear();
            tbCourseCode3.Clear();
            tbSection3.Clear();
            tbDescription3.Clear();
            tbLecUnit3.Clear();
            tbLabUnit3.Clear();
            tbCredUnit3.Clear();
            tbTime3.Clear();
            tbDay3.Clear();
            tbRoom3.Clear();
            tbCourseCode4.Clear();
            tbSection4.Clear();
            tbDescription4.Clear();
            tbLecUnit4.Clear();
            tbLabUnit4.Clear();
            tbCredUnit4.Clear();
            tbTime4.Clear();
            tbDay4.Clear();
            tbRoom4.Clear();
            tbCourseCode5.Clear();
            tbSection5.Clear();
            tbDescription5.Clear();
            tbLecUnit5.Clear();
            tbLabUnit5.Clear();
            tbCredUnit5.Clear();
            tbTime5.Clear();
            tbDay5.Clear();
            tbRoom5.Clear();
            tbCourseCode6.Clear();
            tbSection6.Clear();
            tbDescription6.Clear();
            tbLecUnit6.Clear();
            tbLabUnit6.Clear();
            tbCredUnit6.Clear();
            tbTime6.Clear();
            tbDay6.Clear();
            tbRoom6.Clear();
            tbCourseCode7.Clear();
            tbSection7.Clear();
            tbDescription7.Clear();
            tbLecUnit7.Clear();
            tbLabUnit7.Clear();
            tbCredUnit7.Clear();
            tbTime7.Clear();
            tbDay7.Clear();
            tbRoom7.Clear();
            tbTotalCredUnit.Clear();
        }
    }
}