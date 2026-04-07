package com.upm.poc

import android.app.Activity
import android.os.Bundle
import com.upm.poc.unity.AlertWrapper

class MainActivity : Activity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        // For native testing only; in Unity, AlertWrapper is called from C# via JNI
        // AlertWrapper.showAlert()
    }
}
