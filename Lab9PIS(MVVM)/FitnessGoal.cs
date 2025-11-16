namespace Lab9PIS_MVVM_
{
    public class FitnessGoal
    {
        public int targetSteps;
        public int days;

        public FitnessGoal(int x, int y)
        {
            targetSteps = x;
            days = y;
        }

        public FitnessGoal()
        {
            targetSteps = 100;
            days = 10;
        }

        public int TargetSteps { get; set; }
        public int Days { get; set; }

        public int StepsPerDay
        {
            get { 
                if (days <= 0 || targetSteps <= 0) return 0;
                return targetSteps / days;
            }
        }
    }
}
