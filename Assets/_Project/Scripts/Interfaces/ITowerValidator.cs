using Project.UI.Views;

namespace Project.Interfaces
{
    public interface ITowerValidator
    {
        public bool CanAddUnit(UIUnitView newUnit, UIUnitView lastUnit);
    }
}