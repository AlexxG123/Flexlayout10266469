using Microsoft.Extensions.DependencyInjection;

namespace Flexlayout10266469
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Flexlayout());
        }
    }
}