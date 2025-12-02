using System.Diagnostics.CodeAnalysis;
using System.Drawing.Text;

namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Aiden Parfitt:
         * Date: November 26, 2025
         * This program rolls one dice or calculates mark stats.
         * */

        //class-level random object
        Random rand = new Random();



        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton
            if (radOneRoll.Checked)
            {
                grpMarkStats.Visible=false;
                grpOneRoll.Show();
                grpMarkStats.ResetText();
            }
            if (radRollStats.Checked)
            {
                grpOneRoll.Show();
                grpMarkStats.Visible = false;
                grpOneRoll.ResetText();
            }


        }

        //add your name to end of form title

        // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            //call the function
            lblDice1.ResetText();
            lblDice2.ResetText();
            lblRollName.ResetText();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //call the function
            DialogResult result = MessageBox.Show("Do you want to reset?" + "\n" + "you will loose all of your progress", "Aiden", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                lblDice1.ResetText();
                lblDice2.ResetText();
                lblRollName.ResetText();
                lstMarks.ResetText();
                lblPass.ResetText();
                lblFail.ResetText();
                lblAverage.ResetText();
                radRollStats.Checked = false;
                radRollStats.Checked = false;
            }
            if (result == DialogResult.Cancel)
            {

            }

        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            //call ftn RollDice, placing returned number into integers

            //place integers into labels

            // call ftn GetName sending total and returning name
            

            //display name in label
            int dice1 = Convert.ToInt32(lblDice1);
            int dice2 = Convert.ToInt32(lblDice2); 


            

        } 
        

        /* Name: ClearOneRoll
         *
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */
        private void ClearOneRoll()
        {
            lblDice1.ResetText();
            lblDice2.ResetText();
            lblRollName.ResetText();
            

        }






        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */
        private void ClearStats()
        {
            nudNumber.Value = 0;
            chkSeed.Checked = false;
            lstMarks.ResetText();
            lblDice1.ResetText();
            lblDice2.ResetText();
            lblRollName.ResetText();
            lstMarks.ResetText();
            lblPass.ResetText();
            lblFail.ResetText();
            lblAverage.ResetText();


        }


        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        private void RollDice(int RollNum)
        {
            int dice1 = Convert.ToInt32(lblDice1.Text);
            int dice2 = Convert.ToInt32(lblDice2.Text);
            if (dice1 > 6)
            {
                MessageBox.Show("Invalid Numerical Value!" + MessageBoxIcon.Error, "Aiden Parfitt");
            }
            if (dice2 > 6)
            {
                MessageBox.Show("Invalid Numerical Value!" + MessageBoxIcon.Error, "Aiden Parfitt");
            }
        
              switch (RollNum)
            {
                case 0:
                    lblDice1.Text = "0";
                    lblDice2.Text = "0";
                    break;
                case 1:
                    lblDice1.Text = "1";
                    lblDice2.Text = "1";
                    break;
                case 2:
                    lblDice1.Text = "2";
                    lblDice2.Text = "2";
                    break;
                case 3:
                    lblDice1.Text = "3";
                    lblDice2.Text = "3";
                    break;
                case 4:
                    lblDice1.Text = "4";
                    lblDice2.Text = "4";
                    break;
                case 5:
                    lblDice1.Text = "5";
                    lblDice2.Text = "5";
                    break;
                case 6:
                    lblDice1.Text = "6";
                    lblDice2.Text = "6";
                    break;
                default:
                    MessageBox.Show("Invalid number!"+ MessageBoxIcon.Error, "Aiden Parfitt");
                    break;
                    


            }
            return;
                
        }


        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Litle Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        *        
        * Anything else = No special name*/
        private int GetName(int Roll)
        {
            int RollNum = Convert.ToInt32(lblRollName.Text);
            RollNum = 12;
            switch (RollNum)
            {
                case 2:
                    lblRollName.Text = "Snake eyes";
                    break;
                case 3:
                    lblRollName.Text = "Little Joe";
                    break;
                case 5:
                    lblRollName.Text = "Fever";
                    break;
                case 7:
                    lblRollName.Text = "most common";
                    break;
                case 9:
                    lblRollName.Text = "Center Field";
                    break;
                case 11:
                    lblRollName.Text = "yo-leven";
                    break;
                case 12:
                    lblRollName.Text = "Boxcars";
                    break;
                default:
                    lblRollName.Text = "No Special Number";
                    break;
            }
            return Roll;
        }



        private void btnSwapNumbers_Click(object sender, EventArgs e)

        {

        
            
        
            //call ftn DataPresent twice sending string returning boolean
            

            //if data present in both labels, call SwapData sending both strings

            //put data back into labels

            //if data not present in either label display error msg
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not)
        * See if string is empty or not*/
        private string DataPresent()
        {
            if (== true) 
            {

            }
            else (== false);
            {

            }
        }


        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private string SwapData()
        {
            
            lblDice1.Text = ToString();
            lblDice2.Text = ToString();
            return null;
           
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            //declare variables and array
            const int SIZE = 6;
            int[] DiceArray = new int[SIZE];
            int seed = Convert.ToInt32(chkSeed.Checked);

            //check if seed value
            if (chkSeed.Checked == true)
            {
                DialogResult result = MessageBox.Show("Do you want a seed value?", "Aiden", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    seed = 1000;
                }
                if (result == DialogResult.No)
                {
                    chkSeed.Checked = false;
                }
            }


            //fill array using random number

            //call CalcStats sending and returning data

            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 
            
        } // end Generate click

        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
    }
}
