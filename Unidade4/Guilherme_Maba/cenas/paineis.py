"""Monta painéis comparativos (grade com legenda) a partir de examples/renders/."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

R = Path("examples/renders")
OUT = Path("minhas_cenas/paineis"); OUT.mkdir(exist_ok=True)
try:
    FONTE = ImageFont.truetype("arial.ttf", 22)
except OSError:
    FONTE = ImageFont.load_default()

def painel(nome, itens, colunas=2, escala=0.5):
    w, h = int(800 * escala), int(600 * escala)
    linhas = (len(itens) + colunas - 1) // colunas
    img = Image.new("RGB", (colunas * w, linhas * (h + 34)), "white")
    d = ImageDraw.Draw(img)
    for i, (arquivo, legenda) in enumerate(itens):
        x, y = (i % colunas) * w, (i // colunas) * (h + 34)
        img.paste(Image.open(R / arquivo).convert("RGB").resize((w, h)), (x, y + 34))
        d.text((x + 8, y + 6), legenda, fill="black", font=FONTE)
    img.save(OUT / f"{nome}.png"); print(OUT / f"{nome}.png")

painel("atividade1_rasterizer_vs_raytracer", [
    ("a1_cena_rasterizer_color.png", "Rasterizador"),
    ("a1_cena_raytracer_color.png", "Ray tracer (sombras)")])
painel("atividade2_backface_depth", [
    ("a1_cena_rasterizer_color.png", "Padrão (cull + depth test)"),
    ("a2_sem_backface_cull_rasterizer_color.png", "Sem backface cull"),
    ("a2_sem_depth_test_rasterizer_color.png", "Sem depth test (chão por último)"),
    ("a1_cena_rasterizer_depth.png", "Buffer de profundidade")])
painel("atividade2_aceleracao", [
    ("a2_brute_force_raytracer_bvh_heatmap.png", "brute_force: heatmap"),
    ("a2_bvh_median_raytracer_bvh_heatmap.png", "bvh_median: heatmap"),
    ("a2_bvh_sah_raytracer_bvh_heatmap.png", "bvh_sah: heatmap"),
    ("a2_bvh_sah_raytracer_color.png", "Imagem final (igual nos 3)")])
painel("atividade3_roughness_metallic", [
    ("a3_roughness_0.0_raytracer_color.png", "Roughness 0"),
    ("a3_roughness_0.5_raytracer_color.png", "Roughness 0.5"),
    ("a3_roughness_1.0_raytracer_color.png", "Roughness 1"),
    ("a3_metallic_1.0_raytracer_color.png", "Metallic 1 (roughness 0.25)")])
painel("atividade3_emissive_albedo", [
    ("a3_emissive_raytracer_color.png", "Emissive amarelo, strength 3"),
    ("a3_albedo_map_raytracer_color.png", "Albedo: Map (BrickWall)")])
painel("atividade3_transparencia", [
    ("a3_transparencia_ior_1.0_rasterizer_color.png", "Rasterizador (sem reflexo/refração)"),
    ("a3_transparencia_ior_1.0_raytracer_color.png", "Ray tracer, IOR 1.0"),
    ("a3_transparencia_ior_1.5_raytracer_color.png", "Ray tracer, IOR 1.5 (vidro)"),
    ("a3_transparencia_ior_2.4_raytracer_color.png", "Ray tracer, IOR 2.4 (diamante)")])
