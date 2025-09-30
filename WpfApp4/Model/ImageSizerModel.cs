using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4.Model
{
    public class ImageSizerModel
    {
        private int _width = 100;
        private int _height = 100;

        public event EventHandler<ImageSizeChangedEventArgs> ImgSizeChanged;

        public int Width
        {
            get
            {
                return _width;
            }
        }

        public int Height
        {
            get
            {
                return _height;
            }
        }

        public void SetWidth(int width)
        {
            if (width >= 0)
            {
                _width = width;
                CheckSize();
            }
        }

        public void SetHeight(int height)
        {
            if (height >= 0)
            {
                _height = height;
                CheckSize();
            }
        }

        private void CheckSize()
        {
            string category;
            if (_width <= 75 && _height <= 75)
            {
                category = "Small";
            }
            else if (_width > 150 && _height > 150)
            {
                category = "Large";
            }
            else
            {
                category = "Medium";
            }
            OnImgSizeChanged(new ImageSizeChangedEventArgs(category));
        }

        protected virtual void OnImgSizeChanged(ImageSizeChangedEventArgs e)
        {
            ImgSizeChanged?.Invoke(this, e);
        }
    }
}