//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Hidden/Physics2D/SDF_CapsuleGeometry" {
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
  GpuProgramID 62436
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
	UNITY_UNIFORM float                fillAlpha;
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[12] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_FILLCOLOR0;
out mediump float vs_LENGTH0;
mediump  vec4 phase0_Output0_4;
out mediump float vs_THICKNESS0;
flat out highp uint vs_FLAGS0;
vec4 u_xlat0;
ivec3 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
bvec2 u_xlatb3;
vec4 u_xlat4;
vec2 u_xlat5;
vec2 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat14;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]));
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlat1.x = u_xlat1.y * 0.5 + u_xlat1.x;
    u_xlat2.xy = u_xlat1.xx * in_POSITION0.xy;
    u_xlat14.x = u_xlat0.w * u_xlat2.y;
    u_xlat3.x = u_xlat0.z * u_xlat2.x + (-u_xlat14.x);
    u_xlat3.y = dot(u_xlat0.wz, u_xlat2.xy);
    u_xlat0.xy = u_xlat0.xy + u_xlat3.xy;
    u_xlat2.x = u_xlat0.x;
    u_xlat0.z = u_xlat1.z;
    u_xlatb3.xy = equal(ivec4(ivec4(transform_plane, transform_plane, transform_plane, transform_plane)), ivec4(3, 1, 0, 0)).xy;
    u_xlat2.yz = (u_xlatb3.y) ? u_xlat0.zy : u_xlat0.yz;
    u_xlat8.xyz = (u_xlatb3.y) ? u_xlat2.xyz : u_xlat0.zyx;
    u_xlat8.xyz = (int(transform_plane) != 0) ? u_xlat8.xyz : u_xlat0.xyz;
    u_xlat0.xyw = u_xlat0.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat2.xxx + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat0.xyz = (u_xlatb3.x) ? u_xlat0.xyz : u_xlat8.xyz;
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat2 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat2;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat2;
    gl_Position = u_xlat0;
    vs_TEXCOORD0 = in_POSITION0;
    u_xlat2 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 3]));
    vs_COLOR0 = u_xlat2;
    u_xlat4.w = u_xlat2.w * fillAlpha;
    u_xlat4.xyz = u_xlat2.xyz;
    u_xlati0.xyz = ivec3(uvec3(uint(floatBitsToUint(u_xlat1.w)) & uint(2u), uint(floatBitsToUint(u_xlat1.w)) & uint(4u), uint(floatBitsToUint(u_xlat1.w)) & uint(1u)));
    u_xlat5.x = u_xlat1.y / u_xlat1.x;
    u_xlat16_2 = (u_xlati0.x != 0) ? u_xlat4 : u_xlat2;
    vs_FILLCOLOR0 = (u_xlati0.z != 0) ? u_xlat16_2 : vec4(0.0, 0.0, 0.0, 0.0);
    u_xlati0.x = (u_xlati0.x != 0) ? int(1) : int(0);
    u_xlati0.y = (u_xlati0.y != 0) ? int(2) : int(0);
    u_xlati0.z = (u_xlati0.z != 0) ? int(4) : int(0);
    u_xlat4.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
    u_xlat4.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
    u_xlat4.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
    u_xlat7.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat4.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
    u_xlat4.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
    u_xlat4.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
    u_xlat7.y = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat7.xy = sqrt(u_xlat7.xy);
    u_xlat7.x = u_xlat7.y + u_xlat7.x;
    u_xlat7.x = u_xlat7.x * 0.5;
    u_xlat7.x = (u_xlatb3.x) ? u_xlat7.x : 1.0;
    u_xlat1.x = u_xlat7.x * u_xlat1.x;
    u_xlat7.x = _ScreenParams.y * hlslcc_mtx4x4glstate_matrix_projection[1].y;
    u_xlat7.x = u_xlat7.x * 0.5;
    u_xlat18 = u_xlat0.w / u_xlat7.x;
    u_xlat14.x = abs(u_xlat18);
    u_xlat18 = _ScreenParams.y * 0.5;
    u_xlat2.x = unity_OrthoParams.x / u_xlat18;
    u_xlatb18 = unity_OrthoParams.w==1.0;
    u_xlat2.y = float(0.833333313);
    u_xlat14.y = float(1.20000005);
    u_xlat7.xy = (bool(u_xlatb18)) ? u_xlat2.xy : u_xlat14.xy;
    u_xlat18 = u_xlat7.x / u_xlat1.x;
    u_xlat18 = u_xlat18 * thickness;
    u_xlat5.y = u_xlat7.y * u_xlat18;
    phase0_Output0_4.xy = u_xlat5.xy;
    u_xlati0.x = u_xlati0.y + u_xlati0.x;
    vs_FLAGS0 = uint(u_xlati0.z) + uint(u_xlati0.x);
vs_LENGTH0 = phase0_Output0_4.x;
vs_THICKNESS0 = phase0_Output0_4.y;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_FILLCOLOR0;
in mediump  float vs_LENGTH0;
in mediump  float vs_THICKNESS0;
flat in highp  uint vs_FLAGS0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump float u_xlat16_0;
vec3 u_xlat1;
float u_xlat2;
ivec3 u_xlati2;
mediump float u_xlat16_3;
vec3 u_xlat4;
mediump vec3 u_xlat16_5;
vec3 u_xlat7;
mediump vec3 u_xlat16_9;
vec2 u_xlat12;
float u_xlat13;
bool u_xlatb13;
float u_xlat19;
void main()
{
    u_xlat16_0 = vs_LENGTH0 * 0.5;
    u_xlat0.x = (-u_xlat16_0);
    u_xlat0.y = float(0.0);
    u_xlat12.y = float(0.0);
    u_xlat1.xy = (-u_xlat0.xy) + vs_TEXCOORD0.xy;
    u_xlat13 = vs_LENGTH0;
    u_xlat19 = u_xlat13 * u_xlat1.x;
    u_xlat2 = u_xlat13 * u_xlat13;
    u_xlat2 = float(1.0) / float(u_xlat2);
    u_xlat19 = u_xlat19 * u_xlat2;
    u_xlat19 = clamp(u_xlat19, 0.0, 1.0);
    u_xlat12.x = u_xlat19 * u_xlat13;
    u_xlat1.xy = (-u_xlat12.xy) + u_xlat1.xy;
    u_xlat1.x = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat16_3 = (-vs_LENGTH0) * 0.5 + 1.0;
    u_xlat7.x = u_xlat16_3 + vs_THICKNESS0;
    u_xlat13 = u_xlat7.x * u_xlat7.x + (-u_xlat1.x);
    u_xlat1.x = sqrt(u_xlat1.x);
    u_xlatb13 = u_xlat13<0.0;
    if(u_xlatb13){discard;}
    u_xlat13 = (-u_xlat7.x) + u_xlat16_3;
    u_xlat19 = (-u_xlat16_3) + u_xlat1.x;
    u_xlat7.x = (-u_xlat7.x) + u_xlat1.x;
    u_xlat1.x = min(abs(u_xlat19), u_xlat1.x);
    u_xlat13 = float(1.0) / u_xlat13;
    u_xlat7.x = u_xlat13 * u_xlat7.x;
    u_xlat7.x = clamp(u_xlat7.x, 0.0, 1.0);
    u_xlat13 = u_xlat7.x * -2.0 + 3.0;
    u_xlat7.x = u_xlat7.x * u_xlat7.x;
    u_xlat7.x = u_xlat7.x * u_xlat13;
    u_xlat7.x = u_xlat7.x * vs_FILLCOLOR0.w;
    u_xlati2.xyz = ivec3(uvec3(uint(vs_FLAGS0) & uint(1u), uint(vs_FLAGS0) & uint(2u), uint(vs_FLAGS0) & uint(4u)));
    u_xlat16_3 = (u_xlati2.z != 0) ? u_xlat7.x : 0.0;
    u_xlat16_9.xyz = (u_xlati2.z != 0) ? vs_FILLCOLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat4.xyz = vec3(u_xlat16_3) * u_xlat16_9.xyz;
    u_xlat1.x = (u_xlati2.y != 0) ? u_xlat1.x : abs(u_xlat19);
    u_xlat1.x = u_xlat1.x + (-vs_THICKNESS0);
    u_xlat7.x = float(1.0) / (-vs_THICKNESS0);
    u_xlat1.x = u_xlat7.x * u_xlat1.x;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat7.x = u_xlat1.x * -2.0 + 3.0;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat1.x = u_xlat1.x * u_xlat7.x;
    u_xlat1.x = u_xlat1.x * vs_COLOR0.w;
    u_xlat16_9.x = (u_xlati2.x != 0) ? u_xlat1.x : 0.0;
    u_xlat16_5.xyz = (u_xlati2.x != 0) ? vs_COLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat1.x = (-u_xlat16_9.x) + 1.0;
    u_xlat7.xyz = u_xlat1.xxx * u_xlat4.xyz;
    u_xlat0.w = u_xlat16_3 * u_xlat1.x + u_xlat16_9.x;
    u_xlat1.xyz = u_xlat16_5.xyz * u_xlat16_9.xxx + u_xlat7.xyz;
    u_xlat19 = float(1.0) / float(u_xlat0.w);
    u_xlat0.xyz = vec3(u_xlat19) * u_xlat1.xyz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 6138 bytes of SPIR-V for Vulkan, which is not text"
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
	UNITY_UNIFORM float                fillAlpha;
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[12] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_FILLCOLOR0;
out mediump float vs_LENGTH0;
mediump  vec4 phase0_Output0_4;
out mediump float vs_THICKNESS0;
flat out highp uint vs_FLAGS0;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
ivec3 u_xlati3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
ivec3 u_xlati4;
vec4 u_xlat5;
float u_xlat6;
vec2 u_xlat12;
vec2 u_xlat15;
bvec2 u_xlatb15;
int u_xlati18;
float u_xlat19;
int u_xlati19;
void main()
{
    u_xlat0 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]));
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlat2 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 3]));
    u_xlati3.xyz = ivec3(uvec3(uint(floatBitsToUint(u_xlat1.w)) & uint(2u), uint(floatBitsToUint(u_xlat1.w)) & uint(4u), uint(floatBitsToUint(u_xlat1.w)) & uint(1u)));
    u_xlati4.x = (u_xlati3.x != 0) ? int(1) : int(0);
    u_xlati4.y = (u_xlati3.y != 0) ? int(2) : int(0);
    u_xlati4.z = (u_xlati3.z != 0) ? int(4) : int(0);
    u_xlati19 = u_xlati4.y + u_xlati4.x;
    vs_FLAGS0 = uint(u_xlati4.z) + uint(u_xlati19);
    u_xlat4.w = u_xlat2.w * fillAlpha;
    u_xlat4.xyz = u_xlat2.xyz;
    u_xlat16_4 = (u_xlati3.x != 0) ? u_xlat4 : u_xlat2;
    vs_FILLCOLOR0 = (u_xlati3.z != 0) ? u_xlat16_4 : vec4(0.0, 0.0, 0.0, 0.0);
    u_xlat19 = u_xlat1.y * 0.5 + u_xlat1.x;
    u_xlat3.x = u_xlat1.y / u_xlat19;
    u_xlat15.xy = vec2(u_xlat19) * in_POSITION0.xy;
    u_xlat5.x = u_xlat0.w * u_xlat15.y;
    u_xlat5.x = u_xlat0.z * u_xlat15.x + (-u_xlat5.x);
    u_xlat5.y = dot(u_xlat0.wz, u_xlat15.xy);
    u_xlat1.xy = u_xlat0.xy + u_xlat5.xy;
    u_xlat0.xyz = u_xlat1.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat1.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat1.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb15.xy = equal(ivec4(ivec4(transform_plane, transform_plane, transform_plane, transform_plane)), ivec4(3, 1, 3, 1)).xy;
    u_xlat5.yz = (u_xlatb15.y) ? u_xlat1.zy : u_xlat1.yz;
    u_xlat5.x = u_xlat1.x;
    u_xlat5.xyz = (u_xlatb15.y) ? u_xlat5.xyz : u_xlat1.zyx;
    u_xlat1.xyz = (int(transform_plane) != 0) ? u_xlat5.xyz : u_xlat1.xyz;
    u_xlat0.xyz = (u_xlatb15.x) ? u_xlat0.xyz : u_xlat1.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat4 = u_xlat4 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat5 = u_xlat4.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat5 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat4.xxxx + u_xlat5;
    u_xlat5 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat4.zzzz + u_xlat5;
    u_xlat4 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)] * u_xlat4.wwww + u_xlat5;
    u_xlatb0 = unity_OrthoParams.w==1.0;
    if(u_xlatb0){
        u_xlat0.x = _ScreenParams.y * 0.5;
        u_xlat0.x = unity_OrthoParams.x / u_xlat0.x;
        u_xlat6 = 0.833333313;
    } else {
        u_xlat12.x = _ScreenParams.y * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati18 + 1)].y;
        u_xlat12.x = u_xlat12.x * 0.5;
        u_xlat0.x = u_xlat4.w / u_xlat12.x;
        u_xlat0.x = abs(u_xlat0.x);
        u_xlat6 = 1.20000005;
    }
    u_xlat1.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
    u_xlat1.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
    u_xlat1.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
    u_xlat12.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat1.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
    u_xlat1.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
    u_xlat1.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
    u_xlat12.y = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12.xy = sqrt(u_xlat12.xy);
    u_xlat12.x = u_xlat12.y + u_xlat12.x;
    u_xlat12.x = u_xlat12.x * 0.5;
    u_xlat12.x = (u_xlatb15.x) ? u_xlat12.x : 1.0;
    u_xlat12.x = u_xlat12.x * u_xlat19;
    u_xlat0.x = u_xlat0.x / u_xlat12.x;
    u_xlat0.x = u_xlat0.x * thickness;
    u_xlat3.y = u_xlat6 * u_xlat0.x;
    gl_Position = u_xlat4;
    vs_TEXCOORD0 = in_POSITION0;
    vs_COLOR0 = u_xlat2;
    phase0_Output0_4.xy = u_xlat3.xy;
vs_LENGTH0 = phase0_Output0_4.x;
vs_THICKNESS0 = phase0_Output0_4.y;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_FILLCOLOR0;
in mediump  float vs_LENGTH0;
in mediump  float vs_THICKNESS0;
flat in highp  uint vs_FLAGS0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump float u_xlat16_0;
vec3 u_xlat1;
float u_xlat2;
ivec3 u_xlati2;
mediump float u_xlat16_3;
vec3 u_xlat4;
mediump vec3 u_xlat16_5;
vec3 u_xlat7;
mediump vec3 u_xlat16_9;
vec2 u_xlat12;
float u_xlat13;
bool u_xlatb13;
float u_xlat19;
void main()
{
    u_xlat16_0 = vs_LENGTH0 * 0.5;
    u_xlat0.x = (-u_xlat16_0);
    u_xlat0.y = float(0.0);
    u_xlat12.y = float(0.0);
    u_xlat1.xy = (-u_xlat0.xy) + vs_TEXCOORD0.xy;
    u_xlat13 = vs_LENGTH0;
    u_xlat19 = u_xlat13 * u_xlat1.x;
    u_xlat2 = u_xlat13 * u_xlat13;
    u_xlat2 = float(1.0) / float(u_xlat2);
    u_xlat19 = u_xlat19 * u_xlat2;
    u_xlat19 = clamp(u_xlat19, 0.0, 1.0);
    u_xlat12.x = u_xlat19 * u_xlat13;
    u_xlat1.xy = (-u_xlat12.xy) + u_xlat1.xy;
    u_xlat1.x = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat16_3 = (-vs_LENGTH0) * 0.5 + 1.0;
    u_xlat7.x = u_xlat16_3 + vs_THICKNESS0;
    u_xlat13 = u_xlat7.x * u_xlat7.x + (-u_xlat1.x);
    u_xlat1.x = sqrt(u_xlat1.x);
    u_xlatb13 = u_xlat13<0.0;
    if(u_xlatb13){discard;}
    u_xlat13 = (-u_xlat7.x) + u_xlat16_3;
    u_xlat19 = (-u_xlat16_3) + u_xlat1.x;
    u_xlat7.x = (-u_xlat7.x) + u_xlat1.x;
    u_xlat1.x = min(abs(u_xlat19), u_xlat1.x);
    u_xlat13 = float(1.0) / u_xlat13;
    u_xlat7.x = u_xlat13 * u_xlat7.x;
    u_xlat7.x = clamp(u_xlat7.x, 0.0, 1.0);
    u_xlat13 = u_xlat7.x * -2.0 + 3.0;
    u_xlat7.x = u_xlat7.x * u_xlat7.x;
    u_xlat7.x = u_xlat7.x * u_xlat13;
    u_xlat7.x = u_xlat7.x * vs_FILLCOLOR0.w;
    u_xlati2.xyz = ivec3(uvec3(uint(vs_FLAGS0) & uint(1u), uint(vs_FLAGS0) & uint(2u), uint(vs_FLAGS0) & uint(4u)));
    u_xlat16_3 = (u_xlati2.z != 0) ? u_xlat7.x : 0.0;
    u_xlat16_9.xyz = (u_xlati2.z != 0) ? vs_FILLCOLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat4.xyz = vec3(u_xlat16_3) * u_xlat16_9.xyz;
    u_xlat1.x = (u_xlati2.y != 0) ? u_xlat1.x : abs(u_xlat19);
    u_xlat1.x = u_xlat1.x + (-vs_THICKNESS0);
    u_xlat7.x = float(1.0) / (-vs_THICKNESS0);
    u_xlat1.x = u_xlat7.x * u_xlat1.x;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat7.x = u_xlat1.x * -2.0 + 3.0;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat1.x = u_xlat1.x * u_xlat7.x;
    u_xlat1.x = u_xlat1.x * vs_COLOR0.w;
    u_xlat16_9.x = (u_xlati2.x != 0) ? u_xlat1.x : 0.0;
    u_xlat16_5.xyz = (u_xlati2.x != 0) ? vs_COLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat1.x = (-u_xlat16_9.x) + 1.0;
    u_xlat7.xyz = u_xlat1.xxx * u_xlat4.xyz;
    u_xlat0.w = u_xlat16_3 * u_xlat1.x + u_xlat16_9.x;
    u_xlat1.xyz = u_xlat16_5.xyz * u_xlat16_9.xxx + u_xlat7.xyz;
    u_xlat19 = float(1.0) / float(u_xlat0.w);
    u_xlat0.xyz = vec3(u_xlat19) * u_xlat1.xyz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 6399 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}