"""Gera as cenas .tcc2 da Atividade 4 (TCC2 - Vinicius Vanelli), no mesmo formato que o
editor grava (editor/io/write.gd): cabeçalho binário (MAGIC, VERSION, tamanho do JSON),
JSON e um bloco binário com as imagens em PNG.

Uso, da raiz do tcc2:  python minhas_cenas/gerar_cenas.py
"""
import copy
import io
import json
import struct
from pathlib import Path

from PIL import Image

MAGIC = 0x32434354
VERSION = 1
AQUI = Path(__file__).parent
TEXTURA = AQUI.parent / "examples/assets/textures/BrickWall/BrickWall_Albedo.jpg"


def srgb_para_linear(c):
    # O editor grava as cores convertidas para linear (Color.srgb_to_linear).
    return [round(((v / 255) / 12.92) if v / 255 <= 0.04045 else (((v / 255) + 0.055) / 1.055) ** 2.4, 4)
            for v in c]


def material(cor, roughness=0.5, metallic=0.0, emissive=(0, 0, 0), strength=1.0,
             transparency=0.0, ior=1.5):
    return {
        "albedo": {"constant": srgb_para_linear(cor)},
        "metallic": {"constant": metallic},
        "roughness": {"constant": roughness},
        "emissive": {"constant": srgb_para_linear(emissive)},
        "emissive_strength": strength,
        "transparency": transparency,
        "refractive_index": ior,
    }


def no(nome, t=(0, 0, 0), r=(0, 0, 0), s=(1, 1, 1), **resto):
    entrada = {"name": nome, "transform": {"t": list(t), "r": list(r), "s": list(s)}}
    entrada.update(resto)
    return entrada


def parametros(backface_cull=True, depth_test=True, acceleration="bvh_sah"):
    return {
        "transform": {"method": "stepwise"},
        "rasterization": {"backface_cull": backface_cull, "perspective_correct": True,
                          "depth_test": depth_test},
        "shading": {"reflectance_model": "blinn_phong", "texture_filter": "trilinear"},
        "ray_tracing": {"max_depth": 5, "shadows": True, "reflections": True,
                        "refractions": True, "acceleration": acceleration},
        "output": {"width": 800, "height": 600, "exposure": 0.0, "tonemap": "reinhard"},
    }


def cena_base():
    """Atividade 1: chão (cubo achatado), esfera com um cubo filho, um segundo objeto,
    luz direcional + luz pontual (+ luz de ambiente, que também é a cor do fundo) e a câmera
    enquadrando tudo."""
    esfera = no("Esfera", t=(0, 1.2, 0), r=(0, 35, 0), s=(1.15, 1.15, 1.15),
                geometry={"sphere": {"radius": 1.0}},
                material=material((70, 130, 230), roughness=0.3),
                children=[no("CuboFilho", t=(1.7, 0, 0), r=(0, 0, 25),
                             geometry={"cube": {"half_edge": 0.35}},
                             material=material((220, 60, 50), roughness=0.6))])
    return {
        "roots": [
            no("Camera", t=(0, 3.2, 8.5), r=(-17, 0, 0),
               camera={"perspective": {"fov": 55.0, "near": 0.1, "far": 100.0}}),
            no("Sol", r=(-55, 35, 0),
               light={"directional": {"color": [1.0, 1.0, 1.0], "intensity": 1.0}}),
            no("Ceu", light={"environment": {"color": srgb_para_linear((150, 180, 220)),
                                             "intensity": 0.12}}),
            no("LuzPontual", t=(-2.5, 3.5, 2.5),
               light={"point": {"color": srgb_para_linear((255, 170, 90)), "intensity": 12.0}}),
            no("Chao", t=(0, -0.1, 0), s=(14, 0.2, 14),
               geometry={"cube": {"half_edge": 0.5}},
               material=material((150, 150, 140), roughness=0.9)),
            esfera,
            no("Cubo", t=(-2.6, 0.7, -0.5), r=(0, -25, 0),
               geometry={"cube": {"half_edge": 0.7}},
               material=material((90, 190, 110), roughness=0.5)),
        ],
        "meshes": [],
        "images": [],
        "parameters": parametros(),
    }


def esfera(cena):
    return next(r for r in cena["roots"] if r["name"] == "Esfera")


def gravar(nome, cena, imagens=()):
    blob = bytearray()
    cena["images"] = []
    for dados in imagens:
        while len(blob) % 4:
            blob.append(0)
        cena["images"].append({"offset": len(blob), "length": len(dados)})
        blob += dados
    chunk = json.dumps(cena, ensure_ascii=False).encode("utf-8")
    while len(chunk) % 4:
        chunk += b" "
    (AQUI / f"{nome}.tcc2").write_bytes(struct.pack("<III", MAGIC, VERSION, len(chunk)) + chunk + blob)
    print(nome)


def variante(**mudancas_material):
    cena = cena_base()
    esfera(cena)["material"].update(mudancas_material)
    return cena


def main():
    # Atividade 1
    gravar("a1_cena", cena_base())

    # Atividade 2: parâmetros de cena
    for nome, kw in [("a2_sem_backface_cull", {"backface_cull": False}),
                     ("a2_sem_depth_test", {"depth_test": False}),
                     ("a2_brute_force", {"acceleration": "brute_force"}),
                     ("a2_bvh_median", {"acceleration": "bvh_median"}),
                     ("a2_bvh_sah", {"acceleration": "bvh_sah"})]:
        cena = cena_base()
        cena["parameters"] = parametros(**kw)
        if nome == "a2_sem_depth_test":
            # O chão vai para o fim da lista: sem depth test, quem é desenhado por último
            # ganha o pixel, então ele cobre os objetos que estão em cima dele.
            chao = next(r for r in cena["roots"] if r["name"] == "Chao")
            cena["roots"].remove(chao)
            cena["roots"].append(chao)
        gravar(nome, cena)

    # Atividade 3: parâmetros de material (na esfera)
    for r in (0.0, 0.5, 1.0):
        gravar(f"a3_roughness_{r}", variante(roughness={"constant": r}))
    for m in (0.0, 1.0):
        gravar(f"a3_metallic_{m}", variante(metallic={"constant": m}, roughness={"constant": 0.25}))
    gravar("a3_emissive", variante(emissive={"constant": srgb_para_linear((255, 200, 40))},
                                   emissive_strength=3.0))

    png = io.BytesIO()
    Image.open(TEXTURA).convert("RGB").resize((512, 512)).save(png, "PNG")
    cena = variante(albedo={"map": 0})
    gravar("a3_albedo_map", cena, [png.getvalue()])

    for ior in (1.0, 1.5, 2.4):
        gravar(f"a3_transparencia_ior_{ior}",
               variante(transparency=0.9, refractive_index=ior,
                        roughness={"constant": 0.05}))


if __name__ == "__main__":
    main()
