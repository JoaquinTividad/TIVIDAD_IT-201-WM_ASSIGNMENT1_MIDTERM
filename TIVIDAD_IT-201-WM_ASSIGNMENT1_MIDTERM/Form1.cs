using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TIVIDAD_IT_201_WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            foreach (GroupBox gb in this.Controls.OfType<GroupBox>())
            {
                foreach (TextBox tb in gb.Controls.OfType<TextBox>())
                {
                    if (!string.IsNullOrWhiteSpace(tb.Text))
                    {
                        tb.Clear();
                    }
                }
            }

            foreach (Control c in this.Controls)
            {
                if (c is TextBox tb)
                {
                    if (!string.IsNullOrWhiteSpace(tb.Text))
                    {
                        tb.Clear();
                    }
                }
            }

            finalfinalgradelabel.Text = "0.0";
        }

        private double ValidateInput(string scoreText, string totalText)
        {
            try
            {
                double score = double.Parse(scoreText);
                double total = double.Parse(totalText);

                double percent = (score / total) * 60 + 40;

                if (score > total)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return 0;
                }

                if (score < 0 || total < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return 0;
                }

                if (total == 0)
                {
                    MessageBox.Show("Total score cannot be zero.");
                    return 0;
                }

                return percent;
            }

            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
                return 0;
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
                return 0;
            }
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            //Prelim 
            try
            {
                double[] prelimClassScores =
                {
                    ValidateInput(prelim_assignment1score_textBox.Text, prelim_assignment1total_textBox.Text),
                    ValidateInput(prelim_assignment2score_textBox.Text, prelim_assignment2total_textBox.Text),
                    ValidateInput(prelim_seatwork1score_textBox.Text, prelim_seatwork1total_textBox.Text),
                    ValidateInput(prelim_seatwork2score_textBox.Text, prelim_seatwork2total_textBox.Text),
                    ValidateInput(prelim_Recitation1score_textBox.Text, prelim_Recitation1total_textBox.Text),
                    ValidateInput(prelim_Recitation2score_textBox.Text, prelim_Recitation2total_textBox.Text)
                };

                double prelimClassPerformance = 0;
                for (int i = 0; i < prelimClassScores.Length; i++)
                {
                    prelimClassPerformance += prelimClassScores[i];
                }
                prelimClassPerformance /= prelimClassScores.Length;

                double[] prelimquiz =
                {
                    ValidateInput(prelimQuiz1score_textBox.Text, prelimQuiz1total_textBox.Text),
                    ValidateInput(prelimQuiz2score_textBox.Text, prelimQuiz2total_textBox.Text),
                    ValidateInput(prelimQuiz3score_textBox.Text, prelimQuiz3total_textBox.Text)
                };

                double prelimQuizzes = 0;
                for (int i = 0; i < prelimquiz.Length; i++)
                {
                    prelimQuizzes += prelimquiz[i];
                }

                prelimQuizzes /= prelimquiz.Length;

                double[] prelimlabs =
                {
                    ValidateInput(prelimLab1score_textBox.Text, prelimLab1total_textBox.Text),
                    ValidateInput(prelimLab2score_textBox.Text, prelimLab2total_textBox.Text),
                    ValidateInput(prelimLab3score_textBox.Text, prelimLab3total_textBox.Text),
                    ValidateInput(prelimLab4score_textBox.Text, prelimLab4total_textBox.Text),
                };

                double prelimlab = 0;
                for (int i = 0; i < prelimlabs.Length; i++)
                {
                    prelimlab += prelimlabs[i];
                }

                prelimlab /= prelimlabs.Length;

                double[] prelimlabexams =
                {
                    ValidateInput(prelimLabExam1score_textBox.Text,prelimLabExam1total_textBox.Text),
                    ValidateInput(prelimLabExam2score_textBox.Text,prelimLabExam2total_textBox.Text)
                };

                double prelimlabexam = 0;
                for (int i = 0; i < prelimlabexams.Length; i++)
                {
                    prelimlabexam += prelimlabexams[i];
                }

                prelimlabexam /= prelimlabexams.Length;

                double prelimwrittenExam = ValidateInput(prelimExamscore_textBox.Text, prelimExamtotal_textBox.Text);

                double prelim = (prelimClassPerformance * 0.10) + (prelimlab * 0.10) + (prelimQuizzes * 0.20) + (prelimlabexam * 0.20) + (prelimwrittenExam * 0.40);

                //midterms

                double[] midtermClassScores =
                {
                ValidateInput(midterm_assignment1score_textBox.Text, midterm_assignment1total_textBox.Text),
                ValidateInput(midterm_assignment2score_textBox.Text, midterm_assignment2total_textBox.Text),
                ValidateInput(midterm_seatwork1score_textBox.Text, midterm_seatwork1score_textBox.Text),
                ValidateInput(midterm_seatwork2score_textBox.Text, midterm_seatwork2total_textBox.Text),
                ValidateInput(midterm_Recitation1score_textBox.Text, midterm_Recitation1total_textBox.Text),
                ValidateInput(midterm_Recitation2score_textBox.Text, midterm_Recitation2total_textBox.Text)
                };

                double midtermClassPerformance = 0;
                for (int i = 0; i < midtermClassScores.Length; i++)
                {
                    midtermClassPerformance += midtermClassScores[i];
                }
                midtermClassPerformance /= midtermClassScores.Length;

                double[] midtermquiz =
                {
                ValidateInput(midtermQuiz1score_textBox.Text, midtermQuiz1total_textBox.Text),
                ValidateInput(midtermQuiz2score_textBox.Text, midtermQuiz2total_textBox.Text),
                ValidateInput(midtermQuiz3score_textBox.Text, midtermQuiz3total_textBox.Text)
                };

                double midtermQuizzes = 0;
                for (int i = 0; i < midtermquiz.Length; i++)
                {
                    midtermQuizzes += midtermquiz[i];
                }

                midtermQuizzes /= midtermquiz.Length;

                double[] midtermlabs =
                {
                ValidateInput(midtermLab1score_textBox.Text, midtermLab1total_textBox.Text),
                ValidateInput(midtermLab2score_textBox.Text, midtermLab2total_textBox.Text),
                ValidateInput(midtermLab3score_textBox.Text, midtermLab3total_textBox.Text),
                ValidateInput(midtermLab4score_textBox.Text, midtermLab4total_textBox.Text),
                };

                double midtermlab = 0;
                for (int i = 0; i < midtermlabs.Length; i++)
                {
                    midtermlab += midtermlabs[i];
                }

                midtermlab /= midtermlabs.Length;

                double[] midtermlabexams =
                {
                ValidateInput(midtermLabExam1score_textBox.Text, midtermLabExam1total_textBox.Text),
                ValidateInput(midtermLabExam2score_textBox.Text, midtermLabExam2total_textBox.Text)
                };

                double midtermlabexam = 0;
                for (int i = 0; i < midtermlabexams.Length; i++)
                {
                    midtermlabexam += midtermlabexams[i];
                }

                midtermlabexam /= midtermlabexams.Length;

                double midtermwrittenExam = ValidateInput(midtermExamscore_textBox.Text, midtermExamtotal_textBox.Text);

                double midterm = (midtermClassPerformance * 0.10) + (midtermlab * 0.10) + (midtermQuizzes * 0.20) + (midtermlabexam * 0.20) + (midtermwrittenExam * 0.40);

                //finals

                double[] finalClassScores =
                {
                    ValidateInput(final_assignment1score_textBox.Text, final_assignment1total_textBox.Text),
                    ValidateInput(final_assignment2score_textBox.Text, final_assignment2total_textBox.Text),
                    ValidateInput(final_seatwork1score_textBox.Text, final_seatwork1score_textBox.Text),
                    ValidateInput(final_seatwork2score_textBox.Text, final_seatwork2total_textBox.Text),
                    ValidateInput(final_Recitation1score_textBox.Text, final_Recitation1total_textBox.Text),
                    ValidateInput(final_Recitation2score_textBox.Text, final_Recitation2total_textBox.Text)
                };

                double finalClassPerformance = 0;
                for (int i = 0; i < finalClassScores.Length; i++)
                {
                    finalClassPerformance += finalClassScores[i];
                }

                finalClassPerformance /= finalClassScores.Length;

                double[] finalquiz =
                {
                    ValidateInput(finalQuiz1score_textBox.Text, finalQuiz1total_textBox.Text),
                    ValidateInput(finalQuiz2score_textBox.Text, finalQuiz2total_textBox.Text),
                    ValidateInput(finalQuiz3score_textBox.Text, finalQuiz3total_textBox.Text)
                };

                double finalQuizzes = 0;
                for (int i = 0; i < finalquiz.Length; i++)
                {
                    finalQuizzes += finalquiz[i];
                }

                finalQuizzes /= finalquiz.Length;

                double[] finalabs =
                {
                    ValidateInput(finalLab1score_textBox.Text, finalLab1total_textBox.Text),
                    ValidateInput(finalLab2score_textBox.Text, finalLab2total_textBox.Text),
                    ValidateInput(finalLab3score_textBox.Text, finalLab3total_textBox.Text),
                    ValidateInput(finalLab4score_textBox.Text, finalLab4total_textBox.Text)
                };

                double finalab = 0;
                for (int i = 0; i < finalabs.Length; i++)
                {
                    finalab += finalabs[i];
                }

                finalab /= finalabs.Length;

                double[] finalprojectscore =
                {
                    ValidateInput(presentationscore_textBox.Text,presentationtotal_textBox.Text),
                    ValidateInput(manuscriptscore_textBox.Text,manuscriptotal_textBox.Text)
                };

                double finalproject = 0;
                for (int i = 0;  i < finalprojectscore.Length; i++)
                {
                    finalproject += finalprojectscore[i];
                }

                finalproject /= finalprojectscore.Length;

                double finalwrittenExam = ValidateInput(finalExamscore_textBox.Text, finalExamtotal_textBox.Text);

                double final = (finalClassPerformance * 0.05) + (finalab * 0.10) + (finalQuizzes * 0.20) + (finalproject * 0.25) + (finalwrittenExam * 0.40);

                prelimgrade_textBox.Text = prelim.ToString("F2");
                midtermgrade_textBox.Text = midterm.ToString("F2");
                finalgrade_textBox.Text = final.ToString("F2");

                double finalfinal = (prelim * 0.33) + (midterm * 0.33) + (final * 0.33);

                finalfinalgradelabel.Text = finalfinal.ToString("F2");
            }

            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
            }
        }

        private void prelimQuiz1total_textBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
