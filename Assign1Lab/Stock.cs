using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Assign1Lab
{
    public class Stock
    {

        public event EventHandler<StockNotification> StockEvent;
        //Name of our stock.
        private string _name;
        //Starting value of the stock.
        private int _initialValue;
        //Max change of the stock that is possible.
        private int _maxChange;
        //Threshold value where we notify subscribers to the event.
        private int _threshold;
        //Amount of changes the stock goes through.
        private int _numChanges;
        //Current value of the stock.
        private int _currentValue;



        private readonly Thread _thread;
        public string StockName { get => _name; set => _name = value; }
        public int InitialValue;
        public int CurrentValue;
        public int MaxChange;
        public int Threshold;
        public int NumChanges;


        public Stock(string name, int startingValue, int maxChange, int threshold)
        {
            _name = name;
            _initialValue = startingValue;
            _currentValue = InitialValue;
            _maxChange = maxChange;
            _threshold = threshold;
            this._thread = new Thread(new ThreadStart(Activate));
            _thread.;
        }

        public void Activate()
        {
            for (int i = 0; i < 25; i++)
            {
                Thread.Sleep(500); // 1/2 second
                ChangeStockValue();
            }
        }

       
        public void ChangeStockValue()
        {
            var rand = new Random();
            CurrentValue += rand.Next(1, MaxChange);
            NumChanges++;
            if ((CurrentValue - InitialValue) > Threshold)
            { //RAISE THE EVENT
                StockEvent?.Invoke();
            }
        }
    }
}