extends Node
# Tira os prints da Atividade 4 de dentro do editor (autoload via override.cfg).
# Só age quando o editor é aberto com:  editor.exe -- --capturar <pasta_cenas> <pasta_prints>
# Não manda nenhum evento ao Windows: chama os botões e as funções do próprio editor.

var cenas := ""
var saida := ""

func _ready() -> void:
	var args := OS.get_cmdline_user_args()
	if args.size() < 3 or args[0] != "--capturar":
		return
	cenas = args[1]
	saida = args[2]
	_rodar.call_deferred()

func _quadros(n: int) -> void:
	for i in n:
		await get_tree().process_frame

func _print(nome: String) -> void:
	await _quadros(5)
	await RenderingServer.frame_post_draw
	var img := get_tree().root.get_texture().get_image()
	var caminho := saida.path_join(nome + ".png")
	img.save_png(caminho)
	print("print: ", caminho)

func _abrir(main, nome: String) -> void:
	main._open_scene(cenas.path_join(nome + ".tcc2"))
	await _quadros(10)

func _no(main, nome: String) -> Node:
	return main.root.find_child(nome, true, false)

func _tela(pane, alvo: Node3D, deslocamento := Vector2.ZERO) -> Vector2:
	var cam: Camera3D = pane.scene_view.get_camera_3d()
	return cam.unproject_position(alvo.global_position) + deslocamento

# Abre as seções do painel Properties cujo título está na lista (vazia: todas).
func _expandir(main, titulos: Array = []) -> void:
	await _quadros(3)
	for secao in main.properties.find_children("*", "Section", true, false):
		var cabecalho = secao._header()
		if cabecalho != null and (titulos.is_empty() or cabecalho.text in titulos):
			cabecalho.button_pressed = true
	await _quadros(3)

func _desligar_modos(main) -> void:
	for b in main.modes:
		b.button_pressed = false
	await _quadros(5)

func _rodar() -> void:
	await _quadros(30)
	var main = get_tree().current_scene
	var pane = main.sub_viewport_container

	# Atividade 1: cena montada, hierarquia com o filho, luz e câmera
	await _abrir(main, "a1_cena")
	main.hierarchy.select(_no(main, "CuboFilho"))
	await _print("01_hierarquia_cubo_filho_da_esfera")
	main.hierarchy.select(_no(main, "LuzPontual"))
	await _expandir(main)
	await _print("02_luz_pontual_cor_intensidade")
	main.hierarchy.select(_no(main, "Esfera"))
	await _expandir(main, ["SPHERE", "TRANSFORM"])
	await _print("03_esfera_raio")
	main.camera_pov.button_pressed = true
	await _quadros(20)
	await _print("04_camera_pov")
	await _desligar_modos(main)

	# Atividade 2: parâmetros do nó Scene
	main.hierarchy.select(main.root)
	await _expandir(main, ["RASTERIZATION", "RAY TRACING"])
	await _print("05_parametros_da_cena_raster_raytracing")
	main.hierarchy.select(_no(main, "Camera"))
	main.hierarchy.select(main.root)
	await _expandir(main, ["SHADING", "OUTPUT"])
	await _print("05b_parametros_da_cena_shading_output")

	# Atividade 3: material com Albedo em Map
	await _abrir(main, "a3_albedo_map")
	main.hierarchy.select(_no(main, "Esfera"))
	await _expandir(main, ["MATERIAL", "ALBEDO"])
	await _print("06_material_albedo_map")
	await _abrir(main, "a3_transparencia_ior_1.5")
	main.hierarchy.select(_no(main, "Esfera"))
	await _expandir(main, ["MATERIAL"])
	await _print("07_material_transparencia_ior")

	# Atividade 4.1: Pick Triangle
	await _abrir(main, "a1_cena")
	main.pick_triangle.button_pressed = true
	await _quadros(10)
	var cubo: Node3D = _no(main, "Cubo")
	var ponto := _tela(pane, cubo, Vector2(-15, 15))
	pane._picker.hover(ponto)
	await _quadros(5)
	await _print("08_pick_triangle_hover")
	pane._picker.click(ponto)
	await _quadros(30)
	await _print("09_pick_triangle_etapas")
	await _desligar_modos(main)

	# Atividade 4.2: Trace Ray na esfera de vidro
	await _abrir(main, "a3_transparencia_ior_1.5")
	main.trace_ray.button_pressed = true
	await _quadros(30)
	var esfera: Node3D = _no(main, "Esfera")
	ponto = _tela(pane, esfera, Vector2(-18, -12))
	pane._pixels.hover(ponto)
	await _quadros(5)
	await _print("10_trace_ray_lupa")
	pane._pixels.click(ponto)
	await _quadros(60)
	await _print("11_trace_ray_raios")
	await _desligar_modos(main)

	# Atividade 4.3: BVH, median x SAH
	for modo in ["bvh_median", "bvh_sah"]:
		await _abrir(main, "a2_" + modo)
		main.bvh.button_pressed = true
		await _quadros(90)
		for i in 3:
			var tecla := InputEventKey.new()
			tecla.keycode = KEY_EQUAL
			tecla.pressed = true
			pane._bvh.handle(tecla)
			await _quadros(5)
		await _print("12_bvh_" + modo if modo == "bvh_median" else "13_bvh_" + modo)
		await _desligar_modos(main)

	print("captura concluida")
	get_tree().quit()
