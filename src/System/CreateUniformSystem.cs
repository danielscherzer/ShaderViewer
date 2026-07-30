using DefaultEcs;
using OpenTK.Mathematics;
using ShaderViewer.Component.Uniform;
using System;
using System.Collections.Generic;

namespace ShaderViewer.System;

internal static class CreateUniformSystem
{
	private static Type? GetType(string typeName)
	{
		return typeName switch
		{
			"float" => typeof(float),
			"vec2" => typeof(Vector2),
			"vec3" => typeof(Vector3),
			"vec4" => typeof(Vector4),
			"mat2" => typeof(Matrix2),
			"mat3" => typeof(Matrix3),
			"mat4" => typeof(Matrix4),
			_ => Type.GetType(typeName),
		};
	}

	internal static void ParseShaderSource(World world, string shaderSource)
	{
		Dictionary<string, UniformValue> oldValues = [];
		foreach (var entity in world.GetEntities().With<UniformName>().AsEnumerable())
		{
			oldValues[entity.Get<UniformName>().Name] = entity.Get<UniformValue>();
			entity.Dispose();
		}
		var uniformDeclaration = GLSLhelper.Extract.Uniforms(GLSLhelper.Transformation.RemoveComments(shaderSource));
		foreach ((string typeName, string name) in uniformDeclaration)
		{
			var type = GetType(typeName);
			if (type is null) continue;
			var uniform = world.CreateEntity();
			uniform.Set(new UniformName(name));
			if (oldValues.TryGetValue(name, out var value))
			{
				uniform.Set(value);
			}
			else
			{
				var instance = Activator.CreateInstance(type);
				if (instance != null)
				{
					uniform.Set(new UniformValue(instance));
				}
			}
		}
	}
}