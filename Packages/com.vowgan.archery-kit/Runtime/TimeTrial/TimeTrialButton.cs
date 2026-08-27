namespace Vowgan.ArcheryKit
{

    public enum TrialTrigger
    {
        StartGame,
        EndGame,
    }
    
    public class TimeTrialButton : ArrowTargetBase
    {
        
        public TrialTrigger Trigger;
        public TimeTrial Trial;
        
        
        protected override void OnHit(ArrowProp arrow)
        {
            base.OnHit(arrow);
            if (!localPlayer.IsOwner(arrow.gameObject)) return;
            switch (Trigger)
            {
                case TrialTrigger.StartGame:
                    Trial._StartGame();
                    break;
                case TrialTrigger.EndGame:
                    Trial._EndGame();
                    break;
            }
        }
    }
}