using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public static class PlaceholderHelper
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int SendMessage(
        IntPtr hWnd,
        int msg,
        int wParam,
        string lParam);

    private const int EM_SETCUEBANNER = 0x1501;

    public static void Set(TextBox textBox, string placeholder)
    {
        if (textBox.IsHandleCreated)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
        }
        else
        {
            textBox.HandleCreated += (s, e) =>
            {
                SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
            };
        }
    }

    public static void Set(RichTextBox rtb, string placeholder)
    {
        rtb.Text = placeholder;
        rtb.ForeColor = Color.Gray;

        rtb.Enter += (s, e) =>
        {
            if (rtb.Text == placeholder)
            {
                rtb.Text = "";
                rtb.ForeColor = Color.Black;
            }
        };

        rtb.Leave += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(rtb.Text))
            {
                rtb.Text = placeholder;
                rtb.ForeColor = Color.Gray;
            }
        };
    }
}