using FitHub.Application.Modules.MachineLearning.Models;
using Microsoft.ML;
using Microsoft.ML.Trainers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.MachineLearning
{
    public class RecommendationModelBuilder
    {
        public void TrainAndSaveModel(string trainingDataPath, string modelSavePath)
        {
            MLContext mlContext = new MLContext();

            // 1. Učitavanje podataka 
            IDataView trainingData = mlContext.Data.LoadFromTextFile<FitnessPlanRating>(
                trainingDataPath, hasHeader: true, separatorChar: ',');

            // 2. Definisanje algoritma (Matrix Factorization)
            var options = new MatrixFactorizationTrainer.Options
            {
                MatrixColumnIndexColumnName = nameof(FitnessPlanRating.UserId),
                MatrixRowIndexColumnName = nameof(FitnessPlanRating.PlanId),
                LabelColumnName = nameof(FitnessPlanRating.Label),
                NumberOfIterations = 20,
                ApproximationRank = 100 // Skriveni "features" koje model sam uči
            };

            var trainerEstimator = mlContext.Recommendation().Trainers
                .MatrixFactorization(options);

            // 3. Treniranje modela
            ITransformer model = trainerEstimator.Fit(trainingData);

            // 4. Spašavanje modela u fajl (npr. "FitnessRecommender.zip")
            mlContext.Model.Save(model, trainingData.Schema, modelSavePath);
        }
    }
}
