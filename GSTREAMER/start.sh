#!/bin/sh
set -e

: "${RTSP_INPUT:?RTSP_INPUT non défini}"
: "${MINIO_ENDPOINT:?}"
: "${MINIO_BUCKET:?}"
: "${MINIO_ACCESS_KEY:?}"
: "${MINIO_SECRET_KEY:?}"

mkdir -p /tmp/hls

gst-launch-1.0 -e \
  rtspsrc location="$RTSP_INPUT" protocols=tcp latency=0 ! \
  rtph264depay ! h264parse config-interval=-1 ! mpegtsmux ! \
  hlssink playlist-location=/tmp/hls/stream.m3u8 location=/tmp/hls/segment_%05d.ts \
          target-duration=2 max-files=10 &

GST_PID=$!

while kill -0 $GST_PID 2>/dev/null; do
  mc alias set myminio "$MINIO_ENDPOINT" "$MINIO_ACCESS_KEY" "$MINIO_SECRET_KEY"
  mc mb -p myminio/"$MINIO_BUCKET" >/dev/null 2>&1 || true
  mc cp /tmp/hls/* myminio/"$MINIO_BUCKET"/ --recursive
  sleep 2
done
