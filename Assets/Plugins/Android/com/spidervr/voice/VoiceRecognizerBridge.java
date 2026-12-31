package com.spidervr.voice;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.speech.RecognitionListener;
import android.speech.RecognizerIntent;
import android.speech.SpeechRecognizer;
import android.speech.tts.TextToSpeech;
import java.util.Locale;
import com.unity3d.player.UnityPlayer;
import java.util.ArrayList;

public final class VoiceRecognizerBridge {
    private static SpeechRecognizer recognizer;
    private static String targetObject;
    private static String successMethod;
    private static String errorMethod;
    private static TextToSpeech textToSpeech;
    private static boolean ttsReady = false;

    public static void start(final String objectName, final String onSuccess, final String onError) {
        targetObject = objectName;
        successMethod = onSuccess;
        errorMethod = onError;
        final android.app.Activity activity = UnityPlayer.currentActivity;
        activity.runOnUiThread(new Runnable() {
            @Override public void run() {
                stopInternal();
                if (!SpeechRecognizer.isRecognitionAvailable(activity)) {
                    sendError("Speech recognition is not installed or available on this Quest.");
                    return;
                }
                try {
                    recognizer = SpeechRecognizer.createSpeechRecognizer(activity);
                    recognizer.setRecognitionListener(new RecognitionListener() {
                        @Override public void onReadyForSpeech(Bundle params) {}
                        @Override public void onBeginningOfSpeech() {}
                        @Override public void onRmsChanged(float rmsdB) {}
                        @Override public void onBufferReceived(byte[] buffer) {}
                        @Override public void onEndOfSpeech() {}
                        @Override public void onError(int error) {
                            sendError("Speech recognition error (" + error + "). Please try again.");
                            stopInternal();
                        }
                        @Override public void onResults(Bundle results) {
                            ArrayList<String> matches = results.getStringArrayList(SpeechRecognizer.RESULTS_RECOGNITION);
                            if (matches != null && !matches.isEmpty()) {
                                UnityPlayer.UnitySendMessage(targetObject, successMethod, matches.get(0));
                            } else sendError("I didn't catch that. Try again.");
                            stopInternal();
                        }
                        @Override public void onPartialResults(Bundle partialResults) {}
                        @Override public void onEvent(int eventType, Bundle params) {}
                    });
                    Intent intent = new Intent(RecognizerIntent.ACTION_RECOGNIZE_SPEECH);
                    intent.putExtra(RecognizerIntent.EXTRA_LANGUAGE_MODEL, RecognizerIntent.LANGUAGE_MODEL_FREE_FORM);
                    intent.putExtra(RecognizerIntent.EXTRA_LANGUAGE, "en-US");
                    intent.putExtra(RecognizerIntent.EXTRA_PARTIAL_RESULTS, false);
                    intent.putExtra(RecognizerIntent.EXTRA_MAX_RESULTS, 1);
                    recognizer.startListening(intent);
                } catch (Exception ex) {
                    sendError("Could not open speech recognition: " + ex.getMessage());
                    stopInternal();
                }
            }
        });
    }

    public static void stop() {
        final android.app.Activity activity = UnityPlayer.currentActivity;
        if (activity == null) return;
        activity.runOnUiThread(new Runnable() {
            @Override public void run() { stopInternal(); }
        });
    }

    private static void stopInternal() {
        if (recognizer != null) {
            try { recognizer.cancel(); recognizer.destroy(); } catch (Exception ignored) {}
            recognizer = null;
        }
    }

    public static void speak(final String text) {
        final android.app.Activity activity = UnityPlayer.currentActivity;
        if (activity == null || text == null || text.length() == 0) return;
        activity.runOnUiThread(new Runnable() {
            @Override public void run() {
                if (textToSpeech == null) {
                    textToSpeech = new TextToSpeech(activity, new TextToSpeech.OnInitListener() {
                        @Override public void onInit(int status) {
                            ttsReady = status == TextToSpeech.SUCCESS;
                            if (ttsReady) {
                                textToSpeech.setLanguage(Locale.US);
                                textToSpeech.speak(text, TextToSpeech.QUEUE_FLUSH, null, "spidervr_npc_reply");
                            }
                        }
                    });
                } else if (ttsReady) {
                    textToSpeech.speak(text, TextToSpeech.QUEUE_FLUSH, null, "spidervr_npc_reply");
                }
            }
        });
    }

    private static void sendError(String message) {
        if (targetObject != null && errorMethod != null)
            UnityPlayer.UnitySendMessage(targetObject, errorMethod, message);
    }
}