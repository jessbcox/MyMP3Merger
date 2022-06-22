using System;
using System.Collections.Generic;
using System.IO;
using System.Speech.AudioFormat;
using System.Speech.Recognition;
using System.Threading;
using NAudio.Wave;

namespace SpeechRecognition
{
  public  class Program
  {
    // Indicate whether asynchronous recognition is complete.  
    static bool completed;

    static void Main(string[] args)
    {
      SpeechToTextTest2();
    }

    private static void SpeechToTextTest1()
    {
      using (SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine())
      {
        // Create and load a grammar.  
        Grammar dictation = new DictationGrammar();
        dictation.Name = "Dictation Grammar";

        recognizer.LoadGrammar(dictation);

        // Configure the input to the recognizer.  
        recognizer.SetInputToAudioStream(File.OpenRead(@"C:\Users\Jessica.cox\Downloads\Random\Grammar Girl.mp3"), new SpeechAudioFormatInfo(44100, AudioBitsPerSample.Sixteen, AudioChannel.Mono));

        // Attach event handlers.  
        recognizer.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(SpeechRecognizedHandler);
        recognizer.RecognizeCompleted += new EventHandler<RecognizeCompletedEventArgs>(RecognizeCompletedHandler);

        // Perform recognition of the whole file.  
        Console.WriteLine("Starting asynchronous recognition...");
        completed = false;
        recognizer.RecognizeAsync(RecognizeMode.Multiple);

        while (!completed)
          Thread.Sleep(333);

        Console.WriteLine("Done.");
      }

      Console.WriteLine();
      Console.WriteLine("Press any key to exit...");
      Console.ReadKey();
    }

    private static void SpeechToTextTest2()
    {
      string filePath = @"C:\Users\Jessica.cox\Downloads\Random\Grammar Girl";

      //using (var retMs = new MemoryStream())
      //using (var ms = new MemoryStream(File.ReadAllBytes(filePath + ".mp3")))
      //using (Mp3FileReader reader = new Mp3FileReader(ms))
      using (SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine())
      {
        //var rs = new RawSourceWaveStream(reader, new WaveFormat(16000, 1));

        //using (WaveStream pcmStream = WaveFormatConversionStream.CreatePcmStream(rs))
        //{
        //  WaveFileWriter.WriteWavFileToStream(retMs, pcmStream);
        //  File.WriteAllBytes(filePath + ".wav", retMs.ToArray());
        //}

        // Create and load a grammar.  
        Grammar dictation = new DictationGrammar();
        dictation.Name = "Dictation Grammar";

        recognizer.LoadGrammar(dictation);

        recognizer.SetInputToWaveFile(filePath + ".wav");

        // Attach event handlers.  
        recognizer.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(SpeechRecognizedHandler);
        recognizer.RecognizeCompleted += new EventHandler<RecognizeCompletedEventArgs>(RecognizeCompletedHandler);

        // Perform recognition of the whole file.  
        Console.WriteLine("Starting asynchronous recognition...");
        completed = false;
        recognizer.RecognizeAsync(RecognizeMode.Multiple);

        while (!completed)
          Thread.Sleep(333);

        Console.WriteLine("Done.");
      }

      Console.WriteLine();
      Console.WriteLine("Press any key to exit...");
      Console.ReadKey();
    }

    // Handle the SpeechRecognized event.  
    static void SpeechRecognizedHandler(object sender, SpeechRecognizedEventArgs e)
    {
      string textFile = @"C:\Users\Jessica.cox\Downloads\Random\Grammar Girl - Transcript.txt";

      if (e.Result != null && e.Result.Text != null)
      {
        File.AppendAllText(textFile, e.Result.Text + Environment.NewLine);
        Console.WriteLine($"  Recognized text =  {e.Result.Text}");
      }
      else
        Console.WriteLine("  Recognized text not available.");
    }

    // Handle the RecognizeCompleted event.  
    static void RecognizeCompletedHandler(object sender, RecognizeCompletedEventArgs e)
    {
      if (e.Error != null)
        Console.WriteLine($"  Error encountered, {e.Error.GetType().Name}: {e.Error.Message}");
      if (e.Cancelled)
        Console.WriteLine("  Operation cancelled.");
      if (e.InputStreamEnded)
        Console.WriteLine("  End of stream encountered.");

      completed = true;
    }
  }
}
