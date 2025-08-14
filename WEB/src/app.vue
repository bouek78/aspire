<template>
  <main style="max-width:960px;margin:2rem auto;padding:1rem">
    <h1>POC – Shaka Player (HLS)</h1>
    <video ref="videoRef" controls autoplay playsinline style="width:100%"></video>
    <p v-if="error" style="color:red">{{ error }}</p>
  </main>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import shaka from 'shaka-player/dist/shaka-player.ui.mjs'

const videoRef = ref<HTMLVideoElement | null>(null)
const error = ref<string | null>(null)

onMounted(async () => {
  try {
    shaka.polyfill.installAll()
    if (!shaka.Player.isBrowserSupported()) {
      error.value = 'Navigateur non supporté'
      return
    }
    const player = new shaka.Player(videoRef.value!)
    player.addEventListener('error', (e: any) => {
      error.value = `Erreur Shaka: ${e?.detail?.code ?? 'inconnue'}`
    })
    await player.load('/media/stream.m3u8')
  } catch (e: any) {
    error.value = `Échec de chargement: ${e?.message ?? e}`
  }
})
</script>