#!/bin/bash
# Uso (da raiz do tcc2): bash minhas_cenas/renderizar.sh <cena> <rasterizer|raytracer>
# Roda o viewer, espera ele gravar os PNGs e fecha a janela.
cena="$1"; r="$2"
out="minhas_cenas/stats/${cena}_${r}.txt"
if [ "$r" = rasterizer ]; then last=uv; else last=bvh_heatmap; fi
rm -f "examples/renders/${cena}_${r}_"*.png
start=$(date +%s.%N)
./target/release/examples/viewer.exe "minhas_cenas/${cena}.tcc2" --renderer "$r" > "$out" 2>&1 &
pid=$!
for i in $(seq 1 600); do
  [ -f "examples/renders/${cena}_${r}_${last}.png" ] && grep -q "${last}.png" "$out" && break
  kill -0 $pid 2>/dev/null || break
  sleep 0.2
done
sleep 0.3
taskkill //F //PID $(ps -p $pid -o winpid= 2>/dev/null) >/dev/null 2>&1 || kill $pid 2>/dev/null
wait $pid 2>/dev/null
echo "== $cena $r"; cat "$out"
