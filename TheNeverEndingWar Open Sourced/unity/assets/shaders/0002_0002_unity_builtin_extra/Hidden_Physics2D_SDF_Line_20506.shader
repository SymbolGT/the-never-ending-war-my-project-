//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Hidden/Physics2D/SDF_Line" {
Properties {

}
SubShader {
 LOD 100
 Tags { "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
  LOD 100
  Tags { "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 63088
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
"#ifdef VERTEX
#version 300 es
#ifdef GL_ARB_shader_storage_buffer_object
#extension GL_ARB_shader_storage_buffer_object : enable
#endif
#ifdef GL_ARB_shader_image_load_store
#extension GL_ARB_shader_image_load_store : enable
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 unity_OrthoParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 hlslcc_mtx4x4transform_plane_matrix[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform ShaderConstants {
#endif
	UNITY_UNIFORM float                thickness;
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[10] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_THICKNESS0;
out mediump float vs_RATIO0;
vec2 u_xlat0;
bvec2 u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec2 u_xlat5;
bool u_xlatb5;
vec2 u_xlat10;
void main()
{
    u_xlat0.y = in_POSITION0.y;
    u_xlat0.x = float(0.5);
    u_xlat10.y = float(0.833333313);
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlat2.x = u_xlat1.x * in_POSITION0.x;
    u_xlat2.y = u_xlat1.x * 0.100000001;
    u_xlat0.xy = u_xlat0.xy * u_xlat2.xy;
    u_xlat3 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]));
    u_xlat2.x = u_xlat0.y * u_xlat3.w;
    u_xlat4.x = u_xlat3.z * u_xlat0.x + (-u_xlat2.x);
    u_xlat4.y = dot(u_xlat3.wz, u_xlat0.xy);
    u_xlat3.xy = u_xlat3.xy + u_xlat4.xy;
    u_xlat4.x = u_xlat3.x;
    u_xlat3.z = u_xlat1.y;
    u_xlatb0.xy = equal(ivec4(ivec4(transform_plane, transform_plane, transform_plane, transform_plane)), ivec4(3, 1, 0, 0)).xy;
    u_xlat4.yz = (u_xlatb0.y) ? u_xlat3.zy : u_xlat3.yz;
    u_xlat2.xzw = (u_xlatb0.y) ? u_xlat4.xyz : u_xlat3.zyx;
    u_xlat2.xzw = (int(transform_plane) != 0) ? u_xlat2.xzw : u_xlat3.xyz;
    u_xlat3.xyz = u_xlat3.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat4.xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat1.yyy + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat3.xyz;
    u_xlat2.xzw = (u_xlatb0.x) ? u_xlat3.xyz : u_xlat2.xzw;
    u_xlat3 = u_xlat2.zzzz * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat2.wwww + u_xlat3;
    u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat4;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat3.wwww + u_xlat4;
    gl_Position = u_xlat3;
    vs_TEXCOORD0 = in_POSITION0;
    u_xlat1.xy = vec2(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 1]));
    vs_COLOR0 = u_xlat1.zwxy;
    u_xlat1.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
    u_xlat1.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
    u_xlat1.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
    u_xlat5.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat1.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
    u_xlat1.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
    u_xlat1.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
    u_xlat1.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat1.x = sqrt(u_xlat1.x);
    u_xlat5.x = u_xlat5.x + u_xlat1.x;
    u_xlat5.x = u_xlat5.x * 0.5;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat5.x : 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat2.y;
    u_xlat5.x = _ScreenParams.y * hlslcc_mtx4x4glstate_matrix_projection[1].y;
    u_xlat5.x = u_xlat5.x * 0.5;
    u_xlat5.x = u_xlat3.w / u_xlat5.x;
    u_xlat1.x = abs(u_xlat5.x);
    u_xlat5.x = _ScreenParams.y * 0.5;
    u_xlat10.x = unity_OrthoParams.x / u_xlat5.x;
    u_xlatb5 = unity_OrthoParams.w==1.0;
    u_xlat1.y = 1.20000005;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat10.xy : u_xlat1.xy;
    u_xlat0.x = u_xlat5.x / u_xlat0.x;
    u_xlat0.x = u_xlat0.x * thickness;
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    vs_THICKNESS0 = u_xlat0.x;
    vs_RATIO0 = 5.0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  float vs_THICKNESS0;
in mediump  float vs_RATIO0;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump float u_xlat16_1;
float u_xlat2;
bool u_xlatb2;
float u_xlat4;
void main()
{
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(1.0, -0.0);
    u_xlat4 = u_xlat0.x * 0.5;
    u_xlat4 = clamp(u_xlat4, 0.0, 1.0);
    u_xlat0.xy = (-vec2(u_xlat4)) * vec2(2.0, 0.0) + u_xlat0.xy;
    u_xlat16_1 = vs_RATIO0 + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat16_1;
    u_xlat0.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat2 = vs_THICKNESS0 * vs_THICKNESS0 + (-u_xlat0.x);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x + (-vs_THICKNESS0);
    u_xlatb2 = u_xlat2<0.0;
    if(u_xlatb2){discard;}
    u_xlat2 = float(1.0) / (-vs_THICKNESS0);
    u_xlat0.x = u_xlat2 * u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat2 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat2;
    u_xlat0.x = u_xlat0.x * vs_COLOR0.w;
    SV_Target0.w = u_xlat0.x;
    SV_Target0.xyz = vs_COLOR0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 4395 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#ifdef GL_ARB_shader_storage_buffer_object
#extension GL_ARB_shader_storage_buffer_object : enable
#endif
#ifdef GL_ARB_shader_image_load_store
#extension GL_ARB_shader_image_load_store : enable
#endif
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 unity_OrthoParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4transform_plane_matrix[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform ShaderConstants {
#endif
	UNITY_UNIFORM float                thickness;
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[10] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_THICKNESS0;
out mediump float vs_RATIO0;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec2 u_xlat4;
bvec2 u_xlatb4;
vec4 u_xlat5;
vec4 u_xlat6;
float u_xlat7;
vec3 u_xlat11;
vec2 u_xlat14;
int u_xlati21;
void main()
{
    u_xlat0 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]));
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlat2.xy = vec2(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 1]));
    u_xlat3.x = u_xlat1.x * in_POSITION0.x;
    u_xlat3.y = u_xlat1.x * 0.100000001;
    u_xlat4.x = 0.5;
    u_xlat4.y = in_POSITION0.y;
    u_xlat3.xz = u_xlat3.xy * u_xlat4.xy;
    u_xlat1.x = u_xlat0.w * u_xlat3.z;
    u_xlat4.x = u_xlat0.z * u_xlat3.x + (-u_xlat1.x);
    u_xlat4.y = dot(u_xlat0.wz, u_xlat3.xz);
    u_xlat0.xy = u_xlat0.xy + u_xlat4.xy;
    u_xlat3.xzw = u_xlat0.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
    u_xlat3.xzw = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat0.xxx + u_xlat3.xzw;
    u_xlat3.xzw = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat1.yyy + u_xlat3.xzw;
    u_xlat3.xzw = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat3.xzw;
    u_xlatb4.xy = equal(ivec4(ivec4(transform_plane, transform_plane, transform_plane, transform_plane)), ivec4(3, 1, 0, 0)).xy;
    u_xlat0.z = u_xlat1.y;
    u_xlat5.yz = (u_xlatb4.y) ? u_xlat0.zy : u_xlat0.yz;
    u_xlat5.x = u_xlat0.x;
    u_xlat11.xyz = (u_xlatb4.y) ? u_xlat5.xyz : u_xlat0.zyx;
    u_xlat0.xyz = (int(transform_plane) != 0) ? u_xlat11.xyz : u_xlat0.xyz;
    u_xlat0.xyz = (u_xlatb4.x) ? u_xlat3.xzw : u_xlat0.xyz;
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat5 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat5 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat5;
    u_xlat5 = u_xlat5 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat6 = u_xlat5.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat6 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat5.xxxx + u_xlat6;
    u_xlat6 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat5.zzzz + u_xlat6;
    u_xlat5 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)] * u_xlat5.wwww + u_xlat6;
    u_xlatb0 = unity_OrthoParams.w==1.0;
    if(u_xlatb0){
        u_xlat0.x = _ScreenParams.y * 0.5;
        u_xlat0.x = unity_OrthoParams.x / u_xlat0.x;
        u_xlat7 = 0.833333313;
    } else {
        u_xlat14.x = _ScreenParams.y * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati21 + 1)].y;
        u_xlat14.x = u_xlat14.x * 0.5;
        u_xlat0.x = u_xlat5.w / u_xlat14.x;
        u_xlat0.x = abs(u_xlat0.x);
        u_xlat7 = 1.20000005;
    }
    u_xlat6.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
    u_xlat6.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
    u_xlat6.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
    u_xlat14.x = dot(u_xlat6.xyz, u_xlat6.xyz);
    u_xlat6.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
    u_xlat6.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
    u_xlat6.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
    u_xlat14.y = dot(u_xlat6.xyz, u_xlat6.xyz);
    u_xlat14.xy = sqrt(u_xlat14.xy);
    u_xlat14.x = u_xlat14.y + u_xlat14.x;
    u_xlat14.x = u_xlat14.x * 0.5;
    u_xlat14.x = (u_xlatb4.x) ? u_xlat14.x : 1.0;
    u_xlat14.x = u_xlat14.x * u_xlat3.y;
    u_xlat0.x = u_xlat0.x / u_xlat14.x;
    u_xlat0.x = u_xlat0.x * thickness;
    u_xlat0.x = u_xlat7 * u_xlat0.x;
    gl_Position = u_xlat5;
    vs_TEXCOORD0 = in_POSITION0;
    u_xlat2.zw = u_xlat1.zw;
    vs_COLOR0 = u_xlat2.zwxy;
    vs_THICKNESS0 = u_xlat0.x;
    vs_RATIO0 = 5.0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  float vs_THICKNESS0;
in mediump  float vs_RATIO0;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump float u_xlat16_1;
float u_xlat2;
bool u_xlatb2;
float u_xlat4;
void main()
{
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(1.0, -0.0);
    u_xlat4 = u_xlat0.x * 0.5;
    u_xlat4 = clamp(u_xlat4, 0.0, 1.0);
    u_xlat0.xy = (-vec2(u_xlat4)) * vec2(2.0, 0.0) + u_xlat0.xy;
    u_xlat16_1 = vs_RATIO0 + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat16_1;
    u_xlat0.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat2 = vs_THICKNESS0 * vs_THICKNESS0 + (-u_xlat0.x);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x + (-vs_THICKNESS0);
    u_xlatb2 = u_xlat2<0.0;
    if(u_xlatb2){discard;}
    u_xlat2 = float(1.0) / (-vs_THICKNESS0);
    u_xlat0.x = u_xlat2 * u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat2 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat2;
    u_xlat0.x = u_xlat0.x * vs_COLOR0.w;
    SV_Target0.w = u_xlat0.x;
    SV_Target0.xyz = vs_COLOR0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 4626 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}