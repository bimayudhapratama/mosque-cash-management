using System.Windows.Forms;

public static class ValidationHelper
{
    public static void OnlyLetters(object sender, KeyPressEventArgs e)
    {
        if (!char.IsLetter(e.KeyChar) &&
            !char.IsWhiteSpace(e.KeyChar) &&
            !char.IsControl(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    public static void OnlyNumbers(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) &&
            !char.IsControl(e.KeyChar))
        {
            e.Handled = true;
        }
    }
}