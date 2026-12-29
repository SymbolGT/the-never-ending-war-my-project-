//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Hidden/Physics2D/SDF_Point" {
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
  GpuProgramID 6445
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
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[8] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_THICKNESS0;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bool u_xlatb2;
vec4 u_xlat3;
vec4 u_xlat4;
float u_xlat5;
vec3 u_xlat7;
vec3 u_xlat8;
float u_xlat12;
bool u_xlatb12;
vec2 u_xlat13;
float u_xlat15;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]));
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlatb2 = transform_plane==3;
    if(u_xlatb2){
        u_xlat2.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
        u_xlat2.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
        u_xlat2.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
        u_xlat2.x = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat3.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
        u_xlat3.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
        u_xlat3.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
        u_xlat2.y = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat2.xy = sqrt(u_xlat2.xy);
        u_xlat2.x = u_xlat2.y + u_xlat2.x;
        u_xlat7.xyz = u_xlat0.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
        u_xlat7.xyz = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat0.xxx + u_xlat7.xyz;
        u_xlat7.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat0.zzz + u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.xyz + hlslcc_mtx4x4transform_plane_matrix[3].xyz;
        u_xlat3 = u_xlat7.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat7.xxxx + u_xlat3;
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat7.zzzz + u_xlat3;
        u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
        u_xlat7.x = u_xlat3.y * hlslcc_mtx4x4unity_MatrixVP[1].w;
        u_xlat7.x = hlslcc_mtx4x4unity_MatrixVP[0].w * u_xlat3.x + u_xlat7.x;
        u_xlat7.x = hlslcc_mtx4x4unity_MatrixVP[2].w * u_xlat3.z + u_xlat7.x;
        u_xlat7.x = hlslcc_mtx4x4unity_MatrixVP[3].w * u_xlat3.w + u_xlat7.x;
        u_xlatb12 = unity_OrthoParams.w==1.0;
        u_xlat17 = _ScreenParams.y * 0.5;
        u_xlat3.x = unity_OrthoParams.x / u_xlat17;
        u_xlat2.w = _ScreenParams.y * hlslcc_mtx4x4glstate_matrix_projection[1].y;
        u_xlat2.xw = u_xlat2.xw * vec2(0.5, 0.5);
        u_xlat7.x = u_xlat7.x / u_xlat2.w;
        u_xlat13.x = abs(u_xlat7.x);
        u_xlat3.y = float(0.833333313);
        u_xlat13.y = float(1.20000005);
        u_xlat7.xy = (bool(u_xlatb12)) ? u_xlat3.xy : u_xlat13.xy;
        u_xlat17 = u_xlat0.w * u_xlat7.x;
        u_xlat2.x = u_xlat17 / u_xlat2.x;
        u_xlat3.xy = in_POSITION0.xy * u_xlat2.xx + u_xlat0.xy;
        u_xlat8.xyz = u_xlat3.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
        u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat3.xxx + u_xlat8.xyz;
        u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat0.zzz + u_xlat3.xyz;
        u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat3.xyz;
        u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
        u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat3.xxxx + u_xlat4;
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat3.zzzz + u_xlat4;
        u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
        u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
        u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat4;
        u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat4;
        gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat3.wwww + u_xlat4;
        u_xlat2.x = u_xlat7.x / u_xlat2.x;
        u_xlat2.x = u_xlat7.y * u_xlat2.x;
        vs_THICKNESS0 = u_xlat2.x;
    } else {
        u_xlatb2 = unity_OrthoParams.w==1.0;
        u_xlat7.x = _ScreenParams.y * 0.5;
        u_xlat3.x = unity_OrthoParams.x / u_xlat7.x;
        u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
        u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
        u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
        u_xlat4 = u_xlat4 + hlslcc_mtx4x4unity_ObjectToWorld[3];
        u_xlat7.x = u_xlat4.y * hlslcc_mtx4x4unity_MatrixVP[1].w;
        u_xlat7.x = hlslcc_mtx4x4unity_MatrixVP[0].w * u_xlat4.x + u_xlat7.x;
        u_xlat7.x = hlslcc_mtx4x4unity_MatrixVP[2].w * u_xlat4.z + u_xlat7.x;
        u_xlat7.x = hlslcc_mtx4x4unity_MatrixVP[3].w * u_xlat4.w + u_xlat7.x;
        u_xlat12 = _ScreenParams.y * hlslcc_mtx4x4glstate_matrix_projection[1].y;
        u_xlat12 = u_xlat12 * 0.5;
        u_xlat7.x = u_xlat7.x / u_xlat12;
        u_xlat13.x = abs(u_xlat7.x);
        u_xlat3.y = float(0.833333313);
        u_xlat13.y = float(1.20000005);
        u_xlat2.xy = (bool(u_xlatb2)) ? u_xlat3.xy : u_xlat13.xy;
        u_xlat15 = u_xlat0.w * u_xlat2.x;
        u_xlat0.xy = in_POSITION0.xy * vec2(u_xlat15) + u_xlat0.xy;
        u_xlatb17 = transform_plane==1;
        u_xlat3.yz = (bool(u_xlatb17)) ? u_xlat0.zy : u_xlat0.yz;
        u_xlat3.x = u_xlat0.x;
        u_xlat3.xyz = (bool(u_xlatb17)) ? u_xlat3.xyz : u_xlat0.zyx;
        u_xlat0.xyz = (transform_plane != 0) ? u_xlat3.xyz : u_xlat0.xyz;
        u_xlat3 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat3;
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat3;
        u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
        u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
        u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat4;
        u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat4;
        u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat3.wwww + u_xlat4;
        u_xlatb0 = unity_OrthoParams.w!=1.0;
        u_xlat5 = u_xlat3.w / u_xlat12;
        u_xlat0.x = (u_xlatb0) ? abs(u_xlat5) : u_xlat2.x;
        u_xlat0.x = u_xlat0.x / u_xlat15;
        u_xlat0.x = u_xlat2.y * u_xlat0.x;
        gl_Position = u_xlat3;
        vs_THICKNESS0 = u_xlat0.x;
    }
    vs_TEXCOORD0 = in_POSITION0;
    vs_COLOR0 = u_xlat1;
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
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
bool u_xlatb0;
float u_xlat1;
bool u_xlatb1;
float u_xlat2;
void main()
{
    u_xlat0 = vs_THICKNESS0 + 0.899999976;
    u_xlat1 = dot(vs_TEXCOORD0.xy, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat0 * u_xlat0 + (-u_xlat1);
    u_xlat1 = sqrt(u_xlat1);
    u_xlatb0 = u_xlat0<0.0;
    if(u_xlatb0){discard;}
    u_xlat0 = u_xlat1 + -0.899999976;
    u_xlatb1 = u_xlat1>=0.899999976;
    u_xlat0 = abs(u_xlat0) + (-vs_THICKNESS0);
    u_xlat2 = float(1.0) / (-vs_THICKNESS0);
    u_xlat0 = u_xlat2 * u_xlat0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat2 = u_xlat0 * -2.0 + 3.0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat0 = u_xlat0 * u_xlat2;
    u_xlat0 = (u_xlatb1) ? u_xlat0 : 1.0;
    u_xlat0 = u_xlat0 * vs_COLOR0.w;
    SV_Target0.w = u_xlat0;
    SV_Target0.xyz = vs_COLOR0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 5143 bytes of SPIR-V for Vulkan, which is not text"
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
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[8] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_THICKNESS0;
vec4 u_xlat0;
int u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
vec3 u_xlat2;
bool u_xlatb2;
vec4 u_xlat3;
vec4 u_xlat4;
float u_xlat7;
int u_xlati7;
vec3 u_xlat8;
float u_xlat12;
int u_xlati12;
bool u_xlatb12;
float u_xlat15;
float u_xlat17;
void main()
{
    u_xlat0 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]));
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlatb2 = transform_plane==3;
    if(u_xlatb2){
        u_xlat2.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
        u_xlat2.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
        u_xlat2.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
        u_xlat2.x = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat3.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
        u_xlat3.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
        u_xlat3.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
        u_xlat2.y = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat2.xy = sqrt(u_xlat2.xy);
        u_xlat2.x = u_xlat2.y + u_xlat2.x;
        u_xlat2.x = u_xlat2.x * 0.5;
        u_xlati7 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlatb12 = unity_OrthoParams.w==1.0;
        if(u_xlatb12){
            u_xlat12 = _ScreenParams.y * 0.5;
            u_xlat12 = unity_OrthoParams.x / u_xlat12;
            u_xlat17 = 0.833333313;
        } else {
            u_xlat3.xyz = u_xlat0.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
            u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat0.xxx + u_xlat3.xyz;
            u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat0.zzz + u_xlat3.xyz;
            u_xlat3.xyz = u_xlat3.xyz + hlslcc_mtx4x4transform_plane_matrix[3].xyz;
            u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
            u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat3.xxxx + u_xlat4;
            u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat3.zzzz + u_xlat4;
            u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
            u_xlat8.x = u_xlat3.y * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati7 + 1)].w;
            u_xlat3.x = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati7].w * u_xlat3.x + u_xlat8.x;
            u_xlat3.x = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati7 + 2)].w * u_xlat3.z + u_xlat3.x;
            u_xlat3.x = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati7 + 3)].w * u_xlat3.w + u_xlat3.x;
            u_xlat8.x = _ScreenParams.y * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati7 + 1)].y;
            u_xlat8.x = u_xlat8.x * 0.5;
            u_xlat12 = u_xlat3.x / u_xlat8.x;
            u_xlat12 = abs(u_xlat12);
            u_xlat17 = 1.20000005;
        }
        u_xlat3.x = u_xlat0.w * u_xlat12;
        u_xlat2.x = u_xlat3.x / u_xlat2.x;
        u_xlat3.xy = in_POSITION0.xy * u_xlat2.xx + u_xlat0.xy;
        u_xlat8.xyz = u_xlat3.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
        u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat3.xxx + u_xlat8.xyz;
        u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat0.zzz + u_xlat3.xyz;
        u_xlat3.xyz = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat3.xyz;
        u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
        u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat3.xxxx + u_xlat4;
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat3.zzzz + u_xlat4;
        u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
        u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati7 + 1)];
        u_xlat4 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati7] * u_xlat3.xxxx + u_xlat4;
        u_xlat4 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati7 + 2)] * u_xlat3.zzzz + u_xlat4;
        gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati7 + 3)] * u_xlat3.wwww + u_xlat4;
        u_xlat2.x = u_xlat12 / u_xlat2.x;
        u_xlat2.x = u_xlat17 * u_xlat2.x;
        vs_THICKNESS0 = u_xlat2.x;
    } else {
        u_xlatb2 = unity_OrthoParams.w==1.0;
        if(u_xlatb2){
            u_xlat2.x = _ScreenParams.y * 0.5;
            u_xlat2.x = unity_OrthoParams.x / u_xlat2.x;
            u_xlat7 = 0.833333313;
        } else {
            u_xlati12 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
            u_xlat3 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
            u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat3;
            u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat3;
            u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
            u_xlat17 = u_xlat3.y * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati12 + 1)].w;
            u_xlat17 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati12].w * u_xlat3.x + u_xlat17;
            u_xlat17 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati12 + 2)].w * u_xlat3.z + u_xlat17;
            u_xlat17 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati12 + 3)].w * u_xlat3.w + u_xlat17;
            u_xlat12 = _ScreenParams.y * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati12 + 1)].y;
            u_xlat12 = u_xlat12 * 0.5;
            u_xlat2.x = u_xlat17 / u_xlat12;
            u_xlat2.x = abs(u_xlat2.x);
            u_xlat7 = 1.20000005;
        }
        u_xlat15 = u_xlat0.w * u_xlat2.x;
        u_xlat0.xy = in_POSITION0.xy * vec2(u_xlat15) + u_xlat0.xy;
        u_xlatb12 = transform_plane==1;
        u_xlat3.yz = (bool(u_xlatb12)) ? u_xlat0.zy : u_xlat0.yz;
        u_xlat3.x = u_xlat0.x;
        u_xlat3.xyz = (bool(u_xlatb12)) ? u_xlat3.xyz : u_xlat0.zyx;
        u_xlat0.xyz = (transform_plane != 0) ? u_xlat3.xyz : u_xlat0.xyz;
        u_xlati12 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat3 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat3;
        u_xlat3 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat3;
        u_xlat3 = u_xlat3 + hlslcc_mtx4x4unity_ObjectToWorld[3];
        u_xlat4 = u_xlat3.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati12 + 1)];
        u_xlat4 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati12] * u_xlat3.xxxx + u_xlat4;
        u_xlat4 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati12 + 2)] * u_xlat3.zzzz + u_xlat4;
        u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati12 + 3)] * u_xlat3.wwww + u_xlat4;
        u_xlatb0 = unity_OrthoParams.w!=1.0;
        if(u_xlatb0){
            u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
            u_xlat0.x = _ScreenParams.y * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati0 + 1)].y;
            u_xlat0.x = u_xlat0.x * 0.5;
            u_xlat2.x = u_xlat3.w / u_xlat0.x;
            u_xlat2.x = abs(u_xlat2.x);
        }
        u_xlat0.x = u_xlat2.x / u_xlat15;
        u_xlat0.x = u_xlat7 * u_xlat0.x;
        gl_Position = u_xlat3;
        vs_THICKNESS0 = u_xlat0.x;
    }
    vs_TEXCOORD0 = in_POSITION0;
    vs_COLOR0 = u_xlat1;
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
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
bool u_xlatb0;
float u_xlat1;
bool u_xlatb1;
float u_xlat2;
void main()
{
    u_xlat0 = vs_THICKNESS0 + 0.899999976;
    u_xlat1 = dot(vs_TEXCOORD0.xy, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat0 * u_xlat0 + (-u_xlat1);
    u_xlat1 = sqrt(u_xlat1);
    u_xlatb0 = u_xlat0<0.0;
    if(u_xlatb0){discard;}
    u_xlat0 = u_xlat1 + -0.899999976;
    u_xlatb1 = u_xlat1>=0.899999976;
    u_xlat0 = abs(u_xlat0) + (-vs_THICKNESS0);
    u_xlat2 = float(1.0) / (-vs_THICKNESS0);
    u_xlat0 = u_xlat2 * u_xlat0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat2 = u_xlat0 * -2.0 + 3.0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat0 = u_xlat0 * u_xlat2;
    u_xlat0 = (u_xlatb1) ? u_xlat0 : 1.0;
    u_xlat0 = u_xlat0 * vs_COLOR0.w;
    SV_Target0.w = u_xlat0;
    SV_Target0.xyz = vs_COLOR0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 5585 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}