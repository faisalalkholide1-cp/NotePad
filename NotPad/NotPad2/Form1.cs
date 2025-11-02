using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace NotPad2
{
    public partial class Form1 : Form
    {
        private static bool fi = false;
        private static string fail_name;
        private static string old_text="";
        public Form1()
        {
            InitializeComponent();
            richTextBox1.ContextMenuStrip = contextMenuStrip1;
            menuStrip1.ContextMenuStrip = contextMenuStrip2;
           
            
        }

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            if (richTextBox1.Text != "" && fi==false )
            { 
                
                    DialogResult resalt = MessageBox.Show("هل تريد حفظ التغييرات الى بدون عنوان؟ ", "المفكرة", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (resalt == DialogResult.Yes)
                    {
                        
                        sfd.Title = "Save File";
                        sfd.Filter = "Txt file|*.txt";
                        sfd.FileName = "text1";
                        sfd.InitialDirectory = @"c:\";
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            File.WriteAllText(sfd.FileName, richTextBox1.Text);
                            richTextBox1.Clear();
                        }
                
                    }
                    else if (resalt == DialogResult.No)
                    {
                        richTextBox1.Clear();
                        
                    }
            }

            else if (fi && old_text==richTextBox1.Text)
            {
                richTextBox1.Clear();
                fi = false;
                old_text = "";
            }

            else if(old_text != richTextBox1.Text)
            {
                DialogResult resalt = MessageBox.Show("هل تريد حفظ التغييرات الى  "+ fail_name, "المفكرة", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (resalt == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                    richTextBox1.Clear();
                    old_text = "";
                    fi = false;
                }
                else if (resalt == DialogResult.No)
                {
                    richTextBox1.Clear();
                    fi = false;
                }
                    
                                  
            }

            else
            {
                richTextBox1.Clear();
                old_text = "";
            }


        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "SElect File";
            ofd.Filter = "text files|*.txt";
            ofd.InitialDirectory = @"c:\";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Text = File.ReadAllText(ofd.FileName);
                old_text = richTextBox1.Text;
                fi = true;
                fail_name = ofd.FileName;
            }
        }
        
        private void save()
        {
            
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Save File";
            sfd.Filter = "Txt file|*.txt";
            sfd.FileName = "text1";
            sfd.InitialDirectory = @"c:\";

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                fi = true;
                File.WriteAllText(sfd.FileName, richTextBox1.Text);
                fail_name = sfd.FileName;
                old_text = richTextBox1.Text;
               
            }           
            
                
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            if (fi)
            {                
                File.WriteAllText(fail_name, richTextBox1.Text);
                old_text = richTextBox1.Text;
            }
            else
            {
                save();
            }
            
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            save();           
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(richTextBox1.Text, new Font("Arial",16,FontStyle.Regular),Brushes.Blue,new Point(15,15));
        }

        private void printPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            //MessageBox.Show("m" + fi);
            if (richTextBox1.Text != "" && fi == false)
            {
                //MessageBox.Show("m" + fi);
                DialogResult resalt = MessageBox.Show("هل تريد حفظ التغييرات الى بدون عنوان؟ ", "المفكرة", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (resalt == DialogResult.Yes)
                {

                    sfd.Title = "Save File";
                    sfd.Filter = "Txt file|*.txt";
                    sfd.FileName = "text1";
                    sfd.InitialDirectory = @"c:\";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(sfd.FileName, richTextBox1.Text);    
                        Application.Exit();
                    }

                }
                else if (resalt == DialogResult.No)
                {
                    Application.Exit();

                }
            }

            else if (fi && old_text == richTextBox1.Text)
            {
                Application.Exit();
            }

            else if (old_text != richTextBox1.Text)
            {
                DialogResult resalt = MessageBox.Show("هل تريد حفظ التغييرات الى  " + fail_name, "المفكرة", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (resalt == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                    Application.Exit();
                }
                else if (resalt == DialogResult.No)
                {
                    Application.Exit();
                }


            }

            else
            {
                Application.Exit();
            }

        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            redoToolStripMenuItem.Enabled = true;
            if (richTextBox1.CanUndo == true)
            {
                richTextBox1.Undo();
            }
            
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanRedo == true)
            {
                richTextBox1.Redo();
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            

            if (richTextBox1.Text != "")
            {
                undoToolStripMenuItem.Enabled = true;
                selectAllToolStripMenuItem.Enabled = true;
                findToolStripMenuItem.Enabled = true;
                replaceToolStripMenuItem.Enabled = true;
                findToolStripMenuItem.Enabled = true;
                replaceToolStripMenuItem.Enabled = true;
                undoToolStripMenuItem1.Enabled = true;
                selectedAllToolStripMenuItem.Enabled = true;


            }
            else
            {
                
                selectAllToolStripMenuItem.Enabled = false;
                findToolStripMenuItem.Enabled = false;
                replaceToolStripMenuItem.Enabled = false;
                selectedAllToolStripMenuItem.Enabled = false;
                findToolStripMenuItem.Enabled = false;
                

            }
            
           
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(richTextBox1.SelectedText);
            richTextBox1.SelectedText = "";
            pasteToolStripMenuItem.Enabled = true;
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(richTextBox1.SelectedText);
            pasteToolStripMenuItem.Enabled = true;
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //richTextBox1.Text += Clipboard.GetText();
            if (Clipboard.GetDataObject().GetDataPresent(DataFormats.Text) == true)
            {
                richTextBox1.Paste();
            }
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            undoToolStripMenuItem.Enabled = false;
            redoToolStripMenuItem.Enabled = false;
            cutToolStripMenuItem.Enabled = false;
            copyToolStripMenuItem.Enabled = false;
            selectAllToolStripMenuItem.Enabled = false;
            deleteToolStripMenuItem.Enabled = false;           
            
        }

        private void selectedTextFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog f = new FontDialog();
            f.ShowDialog();
            richTextBox1.SelectionFont = f.Font;
        }

        private void selectedTextColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog c = new ColorDialog();
            c.ShowDialog();
            richTextBox1.SelectionColor = c.Color;
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            richTextBox1.Font = fontDialog1.Font;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            richTextBox1.ForeColor = colorDialog1.Color;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectedText = "";
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                copyToolStripMenuItem.Enabled = true;
                cutToolStripMenuItem.Enabled = true;
                deleteToolStripMenuItem.Enabled = true;

                copyToolStripMenuItem1.Enabled = true;
                cutToolStripMenuItem1.Enabled = true;
                deleteToolStripMenuItem1.Enabled = true;
            }
            else
            {
                copyToolStripMenuItem.Enabled = false;
                cutToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;

                copyToolStripMenuItem1.Enabled = false;
                cutToolStripMenuItem1.Enabled = false;
                deleteToolStripMenuItem1.Enabled = false;
            }
        }

        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
           string searchTerm = "";

            using (Form searchForm = new Form())
            {
                searchForm.Text = "find";
                searchForm.Size = new Size(452, 100); // Adjust the form size as needed based on the image

                Label label = new Label()
                {
                    Text = " Search for",
                    Location = new Point(10, 10),
                    Size = new Size(90, 30), // Adjust the label size as needed based on the image
                    RightToLeft = RightToLeft.Yes // Set the text direction to RightToLeft.Yes for Arabic



                };

                TextBox searchTextBox = new TextBox()
                {
                    Location = new Point(100, 10),
                    Width = 250, // Adjust the textbox width as needed based on the image
                    Height = 20
                };



                Button searchButton = new Button()
                {
                    Text = "Search",
                    Location = new Point(360, 10), // Adjust the button location as needed based on the image
                    Size = new Size(75, 20)
                };
                //امر االتحكم
                searchForm.Controls.AddRange(new Control[] { label, searchTextBox, searchButton });
                //enter
                searchForm.AcceptButton = searchButton;

                searchButton.Click += (s, args) =>
                {
                    searchTerm = searchTextBox.Text;
                    searchForm.DialogResult = DialogResult.OK;
                    searchForm.Close();
                };

                searchForm.ShowDialog();
            }

            // Validate search term (optional)
            if (string.IsNullOrEmpty(searchTerm))
            {
                System.Windows.Forms.MessageBox.Show("Please enter a search term!!!!", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            // Perform the search
            int startIndex = 0;

            // Search for all occurrences of the specified term
            while (startIndex < richTextBox1.Text.Length)
            {
                // Find the next occurrence of the search term
                int foundIndex = richTextBox1.Text.IndexOf(searchTerm, startIndex);

                // Exit the loop if the search term is not found
                if (foundIndex == -1)
                {
                    break;
                }

                // Highlight the found text (optional)
                richTextBox1.Select(foundIndex, searchTerm.Length);
                richTextBox1.SelectionBackColor = Color.OliveDrab; // Change highlight color as needed

                // Scroll to the found text (optional)
                richTextBox1.Select(foundIndex, searchTerm.Length);
                richTextBox1.ScrollToCaret();

                // Move the start index past the found text
                startIndex = foundIndex + searchTerm.Length;
            }

            // Reset the selection and backcolor
            if (startIndex < richTextBox1.Text.Length)
            {

                richTextBox1.Select(startIndex, 0);
                richTextBox1.SelectionBackColor = Color.White;
            }

            // Inform the user of the result
            //System.Windows.Forms.MessageBox.Show("Search complete.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void redingOrderFromLeftToRightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionAlignment == HorizontalAlignment.Right)
            {
                richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
            }
            else
                richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void replaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string searchTerm = "";
            string replacementText = "";
            bool searchAndReplace = false;
            bool replaceAll = false;
            bool replaceOne = false;

            using (Form searchForm = new Form())
            {
                searchForm.Text = "Replace";


                Label label = new Label()
                {
                    Text = "Enter The Search Term :",

                    Location = new Point(10, 10),
                    Size = new Size(120, 20), // Adjust the label size as needed based on the image

                };

                TextBox searchTextBox = new TextBox()
                {
                    Location = new Point(130, 10),
                    Width = 220, // Adjust the textbox width as needed based on the image
                    Height = 20
                };

                Label replaceLabel = new Label()
                {
                    Text = "Enter The Replace Text :",

                    Location = new Point(10, 40),
                    Size = new Size(120, 20), // Adjust the label size as needed based on the image

                };

                TextBox replaceTextBox = new TextBox()
                {
                    Location = new Point(130, 40),
                    Width = 220, // Adjust the textbox width as needed based on the image
                    Height = 20
                };

                Button searchButton = new Button()
                {
                    Text = "Search",

                    Location = new Point(360, 10), // Adjust the button location as needed based on the image
                    Size = new Size(90, 30)
                };

                Button replaceButton = new Button()
                {
                    Text = "Replace",
                    Location = new Point(360, 40), // Adjust the button location as needed based on the image
                    Size = new Size(90, 30)
                };

                Button replaceAllButton = new Button()
                {
                    Text = "Replace All",
                    Location = new Point(360, 80), // Adjust the button location as needed based on the image
                    Size = new Size(90, 30)
                };

                searchForm.Controls.AddRange(new Control[] { label, searchTextBox, replaceLabel, replaceTextBox, searchButton, replaceButton, replaceAllButton });

                // ضبط عرض النموذج بناءً على عرض المحتوى
                int formWidth = Math.Max(replaceAllButton.Right + 10, 300);
                searchForm.ClientSize = new Size(formWidth, replaceAllButton.Bottom + 10);

                searchButton.Click += (s, args) =>
                {
                    searchTerm = searchTextBox.Text;
                    replacementText = replaceTextBox.Text;
                    searchAndReplace = false;
                    replaceAll = false;
                    searchForm.DialogResult = DialogResult.OK;
                    searchForm.Close();
                };

                replaceButton.Click += (s, args) =>
                {
                    searchTerm = searchTextBox.Text;
                    replacementText = replaceTextBox.Text;
                    searchAndReplace = true;
                    replaceAll = false;
                    searchForm.DialogResult = DialogResult.Yes;
                    searchForm.Close();
                };

                replaceAllButton.Click += (s, args) =>
                {
                    searchTerm = searchTextBox.Text;
                    replacementText = replaceTextBox.Text;
                    searchAndReplace = true;
                    replaceAll = true;
                    searchForm.DialogResult = DialogResult.Retry;
                    searchForm.Close();
                };
                searchForm.ShowDialog();
            }

            if (string.IsNullOrEmpty(searchTerm))
            {
                System.Windows.Forms.MessageBox.Show("Please enter the Search term!!!!", "Search error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int startIndex = 0;

            while (startIndex < richTextBox1.Text.Length)
            {
                int foundIndex = richTextBox1.Text.IndexOf(searchTerm, startIndex);

                if (foundIndex == -1)
                {
                    break;
                }

                richTextBox1.Select(foundIndex, searchTerm.Length);
                richTextBox1.SelectionBackColor = Color.Magenta;

                richTextBox1.Select(foundIndex, searchTerm.Length);
                richTextBox1.ScrollToCaret();

                if (searchAndReplace && (!replaceOne || replaceAll))
                {
                    richTextBox1.SelectedText = replacementText;

                    startIndex = foundIndex + replacementText.Length;

                    if (!replaceOne)
                    {
                        replaceOne = true;
                    }
                }
                else
                {
                    startIndex = foundIndex + searchTerm.Length;
                }


            }



        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();
            //MessageBox.Show("m" + fi);
            if (richTextBox1.Text != "" && fi == false)
            {
                //MessageBox.Show("m" + fi);
                DialogResult resalt = MessageBox.Show("هل تريد حفظ التغييرات الى بدون عنوان؟ ", "المفكرة", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (resalt == DialogResult.Yes)
                {

                    sfd.Title = "Save File";
                    sfd.Filter = "Txt file|*.txt";
                    sfd.FileName = "text1";
                    sfd.InitialDirectory = @"c:\";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(sfd.FileName, richTextBox1.Text);
                        Application.Exit();
                    }

                }
                else if (resalt == DialogResult.No)
                {
                    Application.Exit();

                }
            }

            else if (fi && old_text == richTextBox1.Text)
            {
                Application.Exit();
            }

            else if (old_text != richTextBox1.Text)
            {
                DialogResult resalt = MessageBox.Show("هل تريد حفظ التغييرات الى  " + fail_name, "المفكرة", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (resalt == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                    Application.Exit();
                }
                else if (resalt == DialogResult.No)
                {
                    Application.Exit();
                }


            }

            else
            {
                Application.Exit();
            }

        }
    }
}
