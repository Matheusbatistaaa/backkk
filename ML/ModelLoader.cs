using Microsoft.ML.OnnxRuntime;
using System.IO;

namespace PerceptAI.API.ML
{
    /// <summary>
    /// Ponto único de carregamento das sessões ONNX.
    /// Os quatro modelos do pipeline de marcos são opcionais: se algum arquivo faltar,
    /// <see cref="HasLandmarkPipeline"/> fica falso e a API continua com o classificador.
    /// </summary>
    public class ModelLoader
    {
        // Em modo demo o modelo fisiológico não é usado (só o emocional demo é carregado)
        public InferenceSession? PhysioSession { get; }
        public InferenceSession EmotionSession { get; }
        public string EmotionModelPath { get; }
        public bool IsDemoModel { get; }

        public BlazeFaceDetector? FaceDetector { get; }
        public FaceMeshPredictor? FaceMesh { get; }
        public PalmDetector? PalmDetector { get; }
        public HandLandmarkPredictor? HandLandmarks { get; }

        public bool HasLandmarkPipeline =>
            FaceDetector != null && FaceMesh != null && PalmDetector != null && HandLandmarks != null;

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

        public ModelLoader(string physioModelPath, string emotionModelPath, bool isDemoModel, string? landmarkDirectory)
            : this(physioModelPath, emotionModelPath, isDemoModel)
        {
            if (string.IsNullOrWhiteSpace(landmarkDirectory))
                return;

            var faceSession = LoadOptional(Path.Combine(landmarkDirectory, "face_detection_short_range.onnx"));
            var meshSession = LoadOptional(Path.Combine(landmarkDirectory, "face_mesh_Nx3x192x192.onnx"));
            var palmSession = LoadOptional(Path.Combine(landmarkDirectory, "palm_detection_full.onnx"));
            var handSession = LoadOptional(Path.Combine(landmarkDirectory, "hand_landmark_full.onnx"));

            if (faceSession != null) FaceDetector = new BlazeFaceDetector(faceSession);
            if (meshSession != null) FaceMesh = new FaceMeshPredictor(meshSession);
            if (palmSession != null) PalmDetector = new PalmDetector(palmSession);
            if (handSession != null) HandLandmarks = new HandLandmarkPredictor(handSession);
        }

        // Construtor legado: um único arquivo usado para os dois classificadores.
        public ModelLoader(string modelPath)
        {
            IsDemoModel = false;
            EmotionModelPath = modelPath;
            PhysioSession = new InferenceSession(modelPath);
            EmotionSession = new InferenceSession(modelPath);
        }

        private static InferenceSession? LoadOptional(string path)
            => File.Exists(path) ? new InferenceSession(path) : null;
    }
}
