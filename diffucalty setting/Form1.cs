namespace diffucalty_setting
{
    public partial class diffucltySelctor : Form
    {// the golobal verrables goes here 
        string heroName;
        string difficultyLevel;
        public diffucltySelctor()
        {

            InitializeComponent();
        }

        private void easyButton_Click(object sender, EventArgs e)
        {
            difficultyLevel = "easy";
            easyButton.BackColor = Color.Green;
            hardButton.BackColor = Color.White;
            meduimbutton.BackColor = Color.White;
            heroName = nameInput.Text;
        }

        private void beginButton_Click(object sender, EventArgs e)
        {// uses the global verriable for hero name and the diffiucalty level
            outputLabel.Visible = true;
            outputLabel.Text = "Welcome " + heroName + "\n A ture brave hero go forth and conqure the " + difficultyLevel + " path";
        }

        private void meduimbutton_Click(object sender, EventArgs e)
        {
            difficultyLevel = "Meduim";
            meduimbutton.BackColor = Color.Yellow;
            easyButton.BackColor = Color.White;
            hardButton.BackColor = Color.White;
            heroName = nameInput.Text;
        }

        private void hardButton_Click(object sender, EventArgs e)
        {// difficulty level is the global verrable and is being changed when buttons are pressed
            difficultyLevel = "Hard";
            hardButton.BackColor = Color.Red;
            easyButton.BackColor = Color.White;
            meduimbutton.BackColor = Color.White;
            heroName = nameInput.Text;
        }

        private void easyButton_MouseHover(object sender, EventArgs e)
        {
            easyButton.BackColor = Color.Green;
        }

        private void meduimbutton_MouseHover(object sender, EventArgs e)
        {//makes the buttton change color when hovered over
            meduimbutton.BackColor = Color.Yellow;
        }

        private void hardButton_MouseHover(object sender, EventArgs e)
        {
            hardButton.BackColor = Color.Red;
        }
    }
}
