using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    public class PlaceHold
    {

        //recibe el place holder
        public static void Leave(string pHolder, TextBox pText)
        {
            if (pText.Text == string.Empty)
            {
                pText.Text = pHolder;
                pText.ForeColor = Color.DimGray;
            }
        }

        //pierde el place holder
        public static void Enter(string pHolder, TextBox pText)
        {
            if (pText.Text == pHolder)
            {
                pText.Text = string.Empty;
                pText.ForeColor = Color.Black;
            }
        }
    }
}
