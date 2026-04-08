using Microsoft.ML;
using Microsoft.ML.Data;
using StudentPredictionApp.Models;

namespace StudentPredictionApp.Services
{
    public class MLService
    {
        private MLContext _context;
        private ITransformer? _model;

        public MLService()
        {
            _context = new MLContext();
        }

        public void Train(string filePath)
        {
            var data = _context.Data.LoadFromTextFile<StudentData>(
                filePath, hasHeader: true, separatorChar: ',');

            var pipeline = _context.Transforms.Concatenate("Features",
                    nameof(StudentData.StudyHours),
                    nameof(StudentData.Attendance),
                    nameof(StudentData.PreviousScore),
                    nameof(StudentData.SleepHours))
                .Append(_context.Regression.Trainers.Sdca(labelColumnName: "FinalScore"));

            _model = pipeline.Fit(data);
        }

        public List<(StudentData data, double prediction)> PredictAll(string filePath)
        {
            var data = _context.Data.LoadFromTextFile<StudentData>(
                filePath, hasHeader: true, separatorChar: ',');

            if (_model == null)
                throw new InvalidOperationException("Model has not been trained. Call Train() first.");

            var transformed = _model.Transform(data);

            var predictions = _context.Data
                .CreateEnumerable<PredictionOutput>(transformed, false)
                .ToList();

            var original = _context.Data
                .CreateEnumerable<StudentData>(data, false)
                .ToList();

            var result = new List<(StudentData, double)>();

            for (int i = 0; i < original.Count; i++)
            {
                result.Add((original[i], (double)predictions[i].Score));
            }

            return result;
        }
    }
}

