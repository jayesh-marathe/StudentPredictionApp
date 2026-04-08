using Microsoft.ML.Data;

namespace StudentPredictionApp.Models
{
    public class PredictionOutput
    {

        [ColumnName("Score")]
        public float Score { get; set; }
    }
}
