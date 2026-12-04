using Microsoft.ML.OnnxRuntime;
using System.IO;

namespace PerceptAI.API.ML
{
    public class ModelLoader
    {
        // Em modo demo o modelo fisiológico não é usado (só o emocional demo é carregado)
        public InferenceSession? PhysioSession { get; }
        public InferenceSession EmotionSession { get; }
        public string EmotionModelPath { get; }
        public bool IsDemoModel { get; }

        public ModelLoader(string physioModelPath, string emotionModelPath, bool isDemoModel = false)
        {
            IsDemoModel = isDemoModel;
            EmotionModelPath = emotionModelPath;

            EmotionSession = File.Exists(emotionModelPath)
                ? new InferenceSession(emotionModelPath)
                : throw new FileNotFoundException($"Emotion model not found at '{emotionModelPath}'.");

            PhysioSession = isDemoModel
                ? null
                : File.Exists(physioModelPath)
                    ? new InferenceSession(physioModelPath)
                    : throw new FileNotFoundException($"Physio model not found at '{physioModelPath}'.");
        }

        // Legacy constructor for backwards compatibility
        public ModelLoader(string modelPath)
        {
            IsDemoModel = false;
            EmotionModelPath = modelPath;
            PhysioSession = new InferenceSession(modelPath);
            EmotionSession = new InferenceSession(modelPath);
        }
    }
}