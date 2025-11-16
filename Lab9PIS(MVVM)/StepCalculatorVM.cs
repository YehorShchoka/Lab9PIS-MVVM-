using System.ComponentModel;
    
namespace Lab9PIS_MVVM_
{
    public class StepCalculatorVM : INotifyPropertyChanged
    {
        private int targetSteps;
        private int days;

        public int TargetSteps
        {
            get { return targetSteps; }
            set
            {
                targetSteps = value;
                OnPropertyChanged(nameof(StepsPerDay));
            }
        }

        public int Days
        {
            get { return days; }
            set
            {
                days = value;
                OnPropertyChanged(nameof(StepsPerDay));
            }
        }

        public int StepsPerDay
        {
            get
            {
                var goal = new FitnessGoal(TargetSteps, Days);
                return goal.StepsPerDay;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
