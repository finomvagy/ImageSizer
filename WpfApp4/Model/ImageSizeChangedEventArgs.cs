using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4.Model
{
    public class ImageSizeChangedEventArgs : EventArgs
    {
        public string SizeCategory { get; }

        public ImageSizeChangedEventArgs(string sizeCategory)
        {
            SizeCategory = sizeCategory;
        }
    }
}