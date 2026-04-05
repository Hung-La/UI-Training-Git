using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComboBox_IndexTest
{
    public class Index_Test
    {
        private static int _index;
        public event EventHandler IndexChanged;
        public int index
        {
            get { return _index; }
            set 
            { 
                _index = value; 
                
            }
        }

        public void Index_Change(object sender, EventArgs e)
        {
            IndexChanged?.Invoke(sender, e);
        }
    }

}
