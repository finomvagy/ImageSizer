using WpfApp4.Model;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4.ViewModel
{
    public class ImageSizerViewModel : ViewModelBase
    {
        private readonly ImageSizerModel _model;
        private string _pictureSizeLabel;

        public ImageSizerViewModel(ImageSizerModel model)
        {
            _model = model;
            _model.ImgSizeChanged += OnImgSizeChanged;
            _pictureSizeLabel = "Medium";
        }

        public int Width
        {
            get { return _model.Width; }
            set
            {
                if (_model.Width != value)
                {
                    _model.SetWidth(value);
                    OnPropertyChanged(nameof(Width));
                }
            }
        }

        public int Height
        {
            get { return _model.Height; }
            set
            {
                if (_model.Height != value)
                {
                    _model.SetHeight(value);
                    OnPropertyChanged(nameof(Height));
                }
            }
        }

        public string PictureSizeLabel
        {
            get { return _pictureSizeLabel; }
            set
            {
                if (_pictureSizeLabel != value)
                {
                    _pictureSizeLabel = value;
                    OnPropertyChanged(nameof(PictureSizeLabel));
                }
            }
        }

        private void OnImgSizeChanged(object sender, ImageSizeChangedEventArgs e)
        {
            PictureSizeLabel = e.SizeCategory;
        }
    }
}