package com.upm.poc.unity

import android.app.AlertDialog
import androidx.annotation.Keep
import com.unity3d.player.UnityPlayer

@Keep
object AlertWrapper {

    @JvmStatic
    fun showAlert() {
        val activity = UnityPlayer.currentActivity ?: return
        activity.runOnUiThread {
            AlertDialog.Builder(activity)
                .setMessage("유니티 플러그인/UPM PoC입니다.")
                .setPositiveButton("확인") { dialog, _ -> dialog.dismiss() }
                .setCancelable(false)
                .show()
        }
    }
}
