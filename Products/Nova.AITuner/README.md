# 🤖 Nova AI Tuner

**AI-Powered PC Optimization and Performance Tuning**

A sophisticated desktop application that uses local AI to analyze your system and provide intelligent optimization recommendations.

## ✨ Features

- 🧠 **Local AI Analysis** - Llama 3.2 3B model running entirely on your CPU
- 🔒 **Complete Privacy** - No data sent to cloud services
- ⚡ **Real-time Monitoring** - Live system performance tracking
- 🎯 **Smart Optimizations** - AI-driven recommendations based on your usage
- 💬 **AI Assistant** - Interactive chat for system optimization advice
- 🎨 **Futuristic UI** - Cyberpunk-inspired dark theme with purple accents

## 🚀 Quick Start

### Option 1: Easy Launch (Recommended)
Double-click `start-ai-tuner.bat` to automatically start both backend and frontend.

### Option 2: Manual Launch

**1. Start Backend:**
```bash
cd Backend
dotnet run
```

**2. Start Frontend:**
```bash
cd Frontend/nova-ai-tuner
npm run dev
```

## 🌐 Access Points

- **Frontend UI**: http://localhost:9003
- **Backend API**: http://localhost:5003
- **System Monitor**: http://localhost:5002 (if running)

## 📋 Requirements

### Backend
- .NET 8.0 SDK
- Windows 10/11
- 8GB+ RAM (for AI model)
- 3GB free disk space (for AI model)

### Frontend
- Node.js 18+
- npm or yarn

## 🔧 First Run Setup

1. **Install Dependencies:**
   ```bash
   # Backend (if not already done)
   cd Backend
   dotnet restore

   # Frontend
   cd Frontend/nova-ai-tuner
   npm install
   ```

2. **AI Model Download:**
   - First run will automatically download Llama 3.2 3B model (~2GB)
   - Model is stored in: `%APPDATA%/Nova/AITuner/Models/`
   - Download may take 10-30 minutes depending on internet speed

## 🎮 How to Use

### Dashboard
- **System Health**: Real-time overall system performance score
- **Performance Metrics**: CPU, Memory, Storage, and Thermal health
- **AI Recommendations**: Smart optimization suggestions
- **Quick Actions**: One-click optimizations

### AI Assistant
- Ask questions about your system performance
- Get personalized optimization advice
- Receive contextual recommendations based on current system state
- Examples:
  - "How can I improve my system's performance?"
  - "Why is my CPU temperature high?"
  - "What optimizations do you recommend?"

### System Analysis
- Comprehensive AI-powered system evaluation
- Bottleneck detection and analysis
- Performance trend tracking
- Predictive maintenance insights

## 🛠️ Troubleshooting

### Common Issues

**Frontend shows "Connection Failed":**
- Ensure backend is running on port 5003
- Check Windows Firewall settings
- Verify .NET 8.0 is installed

**"Cannot read properties of undefined" errors:**
- This is now fixed in the latest version
- Restart the frontend if you see this error

**AI Model Loading Failed:**
- **Corrupted model**: The system auto-detects and re-downloads corrupted files
- **Insufficient RAM**: Ensure you have 8GB+ total system RAM
- **Antivirus blocking**: Add Nova folder to antivirus exclusions

**Performance Issues:**
- The AI model uses ~2GB RAM when active
- CPU usage is normal during AI analysis (typically 30-60% for 10-30 seconds)
- Background monitoring uses minimal resources (<1% CPU)

### Manual Model Management

If automatic download fails:

1. **Clear model cache:**
   ```
   Delete folder: %APPDATA%/Nova/AITuner/Models/
   ```

2. **Manual download:**
   - Download: [llama-3.2-3b-instruct-q4_k_m.gguf](https://huggingface.co/microsoft/Llama-3.2-3B-Instruct-GGUF/resolve/main/llama-3.2-3b-instruct-q4_k_m.gguf)
   - Place in: `%APPDATA%/Nova/AITuner/Models/llama-3.2-3b-instruct-q4_k_m.gguf`

## 🏗️ Architecture

### Backend (C# .NET 8)
- **Nova Core Integration**: Unified product management
- **AI Engine**: LlamaSharp for local LLM inference
- **System Monitor Integration**: Real-time hardware data
- **REST API**: Comprehensive endpoints for all functionality

### Frontend (React + TypeScript)
- **Modern Stack**: React 18, TypeScript, Tailwind CSS
- **Animations**: Framer Motion for smooth interactions
- **State Management**: React hooks and context
- **API Integration**: Type-safe API client

### AI Model
- **Model**: Llama 3.2 3B Instruct (Q4_K_M quantization)
- **Size**: ~2GB optimized for CPU inference
- **Performance**: 2-10 tokens/second on modern CPUs
- **Privacy**: 100% local - no cloud communication

## 🔍 API Endpoints

### Status & Health
- `GET /api/aituner/status` - Service status
- `GET /api/aituner/health` - System health score

### Analysis & Insights
- `GET /api/aituner/analysis` - Full system analysis
- `GET /api/aituner/insights` - Performance insights
- `POST /api/aituner/analysis/trigger` - Trigger new analysis

### Optimizations
- `GET /api/aituner/recommendations` - All recommendations
- `GET /api/aituner/recommendations/{category}` - Category-specific
- `POST /api/aituner/optimize/{id}` - Apply specific optimization
- `POST /api/aituner/auto-optimize` - Auto-apply safe optimizations

### AI Assistant
- `POST /api/aituner/chat` - Send message to AI
- `POST /api/aituner/ai-summary` - Get AI system summary

## 🤝 Integration

Nova AI Tuner integrates with:
- **Nova System Monitor**: Real-time hardware metrics
- **Nova Core**: Unified product management
- **Nova Hub**: Central application launcher

## 📊 Performance Tips

1. **For best AI performance:**
   - Close unnecessary applications during first analysis
   - Ensure adequate cooling for sustained CPU usage
   - Consider 16GB+ RAM for optimal experience

2. **For system optimization:**
   - Run analysis during typical usage patterns
   - Apply recommendations gradually
   - Monitor results before applying additional optimizations

## 🆘 Support

If you encounter issues:

1. Check the console output in both backend and frontend windows
2. Verify all prerequisites are installed
3. Try restarting the services
4. Clear browser cache if frontend behaves unexpectedly

## 🎯 Roadmap

- [ ] GPU acceleration for AI inference
- [ ] Custom optimization profiles
- [ ] Advanced scheduling and automation
- [ ] Integration with more hardware monitoring tools
- [ ] Machine learning for usage pattern recognition

---

**Nova AI Tuner** - Intelligent system optimization powered by local AI 🚀 