namespace Packman.Models;

public class Player
{       private string _name;
        private int _score;

        public string Name
        {
                get => _name;
                set
                {
                        _name = value;
                }
        }

        public int Score
        {
                get => _score;
                set
                {
                        _score = value;
                }
                
        }
    
}