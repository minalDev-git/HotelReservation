using System.ComponentModel;

namespace Reservoom.ViewModels
{
    //interface that the view in wpf automatically hooks into, and our viewmodel will be able to raise an event on this interface
    public class ViewModelBase : INotifyPropertyChanged
    {
        // when we raise this event, we're going to tell the UI, what bidings to update
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Call this when a property value has changed so that our views can re-grab the propety value and update the UI
        /// </summary>
        protected void OnPropertyChanged(string? propertyName)
        {
            //Take our property changed event, and if anything is subscribed to it, we would invoke it
            // with the sender as this viewmodel and some property changed event args
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
